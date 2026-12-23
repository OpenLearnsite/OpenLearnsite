#!/usr/bin/env python3
"""从 Gitee 同步 Releases（元数据与自定义附件）到当前 GitHub 仓库。"""

from __future__ import annotations

import json
import os
import sys
import tempfile
import urllib.error
import urllib.parse
import urllib.request
from typing import Any

GITEE_REPO = os.environ.get("GITEE_REPO", "nylon26/openlearnsite")
GITEE_TOKEN = os.environ.get("GITEE_TOKEN", "")
GITHUB_REPO = os.environ.get("GITHUB_REPOSITORY") or os.environ.get("GH_REPO", "")
GITHUB_TOKEN = os.environ.get("GITHUB_TOKEN", "")

if not GITHUB_REPO or not GITHUB_TOKEN:
    print("GITHUB_REPOSITORY and GITHUB_TOKEN are required", file=sys.stderr)
    sys.exit(1)


def request_json(method: str, url: str, payload: dict[str, Any] | None = None) -> Any:
    data = None if payload is None else json.dumps(payload, ensure_ascii=False).encode("utf-8")
    headers = {
        "Accept": "application/vnd.github+json",
        "Authorization": f"Bearer {GITHUB_TOKEN}",
        "User-Agent": "OpenLearnsite-Gitee-Mirror",
        "X-GitHub-Api-Version": "2022-11-28",
    }
    if data is not None:
        headers["Content-Type"] = "application/json; charset=utf-8"
    req = urllib.request.Request(url, data=data, method=method, headers=headers)
    try:
        with urllib.request.urlopen(req, timeout=60) as response:
            body = response.read()
            return json.loads(body) if body else None
    except urllib.error.HTTPError as exc:
        detail = exc.read().decode("utf-8", errors="replace")
        raise RuntimeError(f"{method} {url} -> HTTP {exc.code}: {detail[:500]}") from exc


def gitee_get(url: str) -> Any:
    if GITEE_TOKEN:
        sep = "&" if "?" in url else "?"
        url = f"{url}{sep}access_token={urllib.parse.quote(GITEE_TOKEN)}"
    req = urllib.request.Request(url, headers={"User-Agent": "OpenLearnsite-Gitee-Mirror"})
    with urllib.request.urlopen(req, timeout=60) as response:
        return json.loads(response.read())


def fetch_gitee_releases() -> list[dict[str, Any]]:
    releases: list[dict[str, Any]] = []
    page = 1
    while True:
        url = (
            f"https://gitee.com/api/v5/repos/{GITEE_REPO}/releases"
            f"?page={page}&per_page=100&direction=asc"
        )
        batch = gitee_get(url)
        if not isinstance(batch, list) or not batch:
            break
        releases.extend(batch)
        if len(batch) < 100:
            break
        page += 1
    # Gitee 不同接口/版本排序可能不同，统一按创建时间升序创建，最后创建的最新 Release 自然成为 Latest。
    releases.sort(key=lambda item: item.get("created_at") or "")
    return releases


def fetch_github_releases() -> dict[str, dict[str, Any]]:
    result: dict[str, dict[str, Any]] = {}
    page = 1
    while True:
        batch = request_json(
            "GET",
            f"https://api.github.com/repos/{GITHUB_REPO}/releases?per_page=100&page={page}",
        )
        if not isinstance(batch, list) or not batch:
            break
        for release in batch:
            result[release["tag_name"]] = release
        if len(batch) < 100:
            break
        page += 1
    return result


def ensure_tag_exists(tag_name: str) -> None:
    ref = urllib.parse.quote(f"tags/{tag_name}", safe="")
    try:
        request_json("GET", f"https://api.github.com/repos/{GITHUB_REPO}/git/ref/{ref}")
    except RuntimeError as exc:
        raise RuntimeError(
            f"GitHub tag '{tag_name}' 不存在，无法创建同名 Release；请先确认分支/标签同步成功: {exc}"
        ) from exc


def download_to_file(url: str, destination: str) -> int:
    if GITEE_TOKEN and "gitee.com" in url:
        sep = "&" if "?" in url else "?"
        url = f"{url}{sep}access_token={urllib.parse.quote(GITEE_TOKEN)}"
    req = urllib.request.Request(url, headers={"User-Agent": "OpenLearnsite-Gitee-Mirror"})
    total = 0
    with urllib.request.urlopen(req, timeout=120) as response, open(destination, "wb") as handle:
        while True:
            chunk = response.read(1024 * 1024)
            if not chunk:
                break
            handle.write(chunk)
            total += len(chunk)
    return total


def upload_asset(release_id: int, name: str, path: str) -> None:
    url = (
        f"https://uploads.github.com/repos/{GITHUB_REPO}/releases/{release_id}/assets"
        f"?name={urllib.parse.quote(name)}"
    )
    with open(path, "rb") as handle:
        data = handle.read()
    req = urllib.request.Request(
        url,
        data=data,
        method="POST",
        headers={
            "Accept": "application/vnd.github+json",
            "Authorization": f"Bearer {GITHUB_TOKEN}",
            "Content-Type": "application/octet-stream",
            "Content-Length": str(len(data)),
            "User-Agent": "OpenLearnsite-Gitee-Mirror",
            "X-GitHub-Api-Version": "2022-11-28",
        },
    )
    try:
        with urllib.request.urlopen(req, timeout=300) as response:
            response.read()
    except urllib.error.HTTPError as exc:
        detail = exc.read().decode("utf-8", errors="replace")
        raise RuntimeError(f"上传附件 {name} 失败: HTTP {exc.code}: {detail[:500]}") from exc


def is_gitee_auto_archive(asset: dict[str, Any]) -> bool:
    url = asset.get("browser_download_url") or ""
    return "/archive/refs/tags/" in url or "/archive/" in url and url.endswith((".zip", ".tar.gz"))


def main() -> int:
    print(f"Fetching Gitee releases for {GITEE_REPO}...")
    gitee_releases = fetch_gitee_releases()
    gh_releases = fetch_github_releases()
    print(f"Found {len(gitee_releases)} Gitee releases, {len(gh_releases)} existing GitHub releases.")

    created = updated = unchanged = assets_uploaded = 0
    for source in gitee_releases:
        tag = source.get("tag_name")
        if not tag:
            continue
        ensure_tag_exists(tag)

        payload = {
            "name": source.get("name") or tag,
            "body": source.get("body") or "",
            "prerelease": bool(source.get("prerelease")),
            "draft": False,
        }
        existing = gh_releases.get(tag)
        if existing:
            changed = any(
                existing.get(key) != value
                for key, value in (
                    ("name", payload["name"]),
                    ("body", payload["body"]),
                    ("prerelease", payload["prerelease"]),
                    ("draft", False),
                )
            )
            if changed:
                release = request_json(
                    "PATCH",
                    f"https://api.github.com/repos/{GITHUB_REPO}/releases/{existing['id']}",
                    payload,
                )
                updated += 1
                print(f"  updated release {tag}")
            else:
                release = existing
                unchanged += 1
        else:
            release = request_json(
                "POST",
                f"https://api.github.com/repos/{GITHUB_REPO}/releases",
                {"tag_name": tag, **payload},
            )
            created += 1
            print(f"  created release {tag}")

        existing_assets = {asset.get("name"): asset for asset in release.get("assets", [])}
        for source_asset in source.get("assets") or []:
            asset_name = source_asset.get("name")
            asset_url = source_asset.get("browser_download_url")
            if not asset_name or not asset_url:
                continue
            if is_gitee_auto_archive(source_asset):
                # Gitee 自动生成的源码压缩包由 GitHub 自动提供，不重复上传。
                continue
            if asset_name in existing_assets:
                continue
            with tempfile.NamedTemporaryFile(delete=False) as temp:
                temp_path = temp.name
            try:
                size = download_to_file(asset_url, temp_path)
                upload_asset(int(release["id"]), asset_name, temp_path)
                assets_uploaded += 1
                print(f"    uploaded asset {asset_name} ({size} bytes)")
            finally:
                try:
                    os.unlink(temp_path)
                except OSError:
                    pass

    gh_tags = set(gh_releases)
    missing_on_github = [r.get("tag_name") for r in gitee_releases if r.get("tag_name") not in gh_tags]
    if missing_on_github:
        print(f"WARNING: releases not present on GitHub: {missing_on_github}")
    print(
        f"Done: created={created}, updated={updated}, unchanged={unchanged}, "
        f"assets_uploaded={assets_uploaded}"
    )
    return 0


if __name__ == "__main__":
    sys.exit(main())
