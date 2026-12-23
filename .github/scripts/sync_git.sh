#!/usr/bin/env bash
# 从 Gitee 同步所有分支、标签到当前 GitHub 仓库，并在 master 上保留本同步工作流。
set -euo pipefail

GITEE_URL="${GITEE_URL:-https://gitee.com/nylon26/openlearnsite.git}"
GITHUB_URL="${GITHUB_URL:-https://x-access-token:${GITHUB_TOKEN}@github.com/${GITHUB_REPOSITORY}.git}"
MAX_BLOB_BYTES="${MAX_BLOB_BYTES:-$((99 * 1024 * 1024))}"

TMP_DIR="$(mktemp -d)"
trap 'rm -rf "$TMP_DIR"' EXIT

echo "Fetching Gitee mirror..."
git clone --bare --quiet "$GITEE_URL" "$TMP_DIR/gitee.git"

echo "Importing Gitee branches and tags..."
git remote set-url origin "$GITHUB_URL"
git fetch --quiet --force "$TMP_DIR/gitee.git" \
  '+refs/heads/*:refs/remotes/gitee/*' \
  '+refs/tags/*:refs/tags/*'

OLD_MASTER="$(git rev-parse HEAD)"
GITEE_MASTER="$(git rev-parse refs/remotes/gitee/master)"

echo "Syncing non-master branches..."
for branch in $(git for-each-ref --format='%(refname:strip=3)' refs/remotes/gitee); do
  if [ "$branch" = "master" ]; then
    continue
  fi
  echo "  -> branch $branch"
  git push --quiet --force origin "refs/remotes/gitee/${branch}:refs/heads/${branch}"
done

# 找出 Gitee 仓库历史中超过 GitHub 单文件 100MB 上限的 blob。
BIG_BLOBS_FILE="$TMP_DIR/big_blobs.txt"
git --git-dir="$TMP_DIR/gitee.git" rev-list --objects --all \
  | awk '{print $1}' \
  | git --git-dir="$TMP_DIR/gitee.git" cat-file \
      --batch-check='%(objecttype) %(objectname) %(objectsize)' \
  | awk -v limit="$MAX_BLOB_BYTES" '$1 == "blob" && $3 > limit {print $2}' \
  > "$BIG_BLOBS_FILE" || true

create_snapshot_tag_object() {
  local tag="$1"
  local ref="refs/tags/${tag}"
  local type commit tree new_commit new_object
  type="$(git cat-file -t "$ref")"
  commit="$(git rev-parse "$ref^{commit}")"
  tree="$(git rev-parse "$commit^{tree}")"

  # 生成一个只保留该标签文件快照、去掉全部父提交的根提交（保留原始作者/提交者信息与说明）。
  new_commit="$(
    git cat-file commit "$commit" \
      | python3 -c '
import sys
data = sys.stdin.buffer.read()
head, sep, message = data.partition(b"\n\n")
lines = [line for line in head.split(b"\n") if not line.startswith(b"parent ")]
sys.stdout.buffer.write(b"\n".join(lines) + sep + message)
' \
      | git hash-object -t commit -w --stdin
  )"

  if [ "$type" = "tag" ]; then
    new_object="$(
      git cat-file tag "$ref" \
        | python3 -c '
import sys
new_target = sys.argv[1].encode()
data = sys.stdin.buffer.read()
head, sep, message = data.partition(b"\n\n")
lines = []
for line in head.split(b"\n"):
    if line.startswith(b"object "):
        lines.append(b"object " + new_target)
    else:
        lines.append(line)
sys.stdout.buffer.write(b"\n".join(lines) + sep + message)
' "$new_commit" \
        | git hash-object -t tag -w --stdin
    )"
  else
    new_object="$new_commit"
  fi
  printf '%s\n' "$new_object"
}

echo "Syncing tags..."
for tag in $(git for-each-ref --format='%(refname:strip=2)' refs/tags); do
  if [ -s "$BIG_BLOBS_FILE" ] \
    && git rev-list --objects "refs/tags/${tag}" \
      | grep -F -f "$BIG_BLOBS_FILE" >/dev/null; then
    echo "  -> tag $tag (history contains >99MB blob; mirroring as snapshot root commit)"
    OBJECT="$(create_snapshot_tag_object "$tag")"
    SYNC_REF="refs/sync-tags/${tag}"
    git update-ref "$SYNC_REF" "$OBJECT"
    git push --quiet --force origin "${SYNC_REF}:refs/tags/${tag}"
    git update-ref -d "$SYNC_REF"
  else
    echo "  -> tag $tag"
    git push --quiet --force origin "refs/tags/${tag}:refs/tags/${tag}"
  fi
done

echo "Updating master with GitHub sync workflow preserved..."
mkdir -p "$TMP_DIR/github-meta"
cp -a .github "$TMP_DIR/github-meta/"
git checkout --quiet -B master refs/remotes/gitee/master
mkdir -p .github
cp -a "$TMP_DIR/github-meta/.github/." .github/
git add -A

NEW_TREE="$(git write-tree)"
OLD_TREE="$(git rev-parse "${OLD_MASTER}^{tree}")"
OLD_PARENT="$(git rev-parse "${OLD_MASTER}^" 2>/dev/null || true)"
if [ "$OLD_TREE" = "$NEW_TREE" ] && [ "$OLD_PARENT" = "$GITEE_MASTER" ]; then
  echo "master is already up to date."
else
  git -c user.name='github-actions[bot]' \
      -c user.email='41898282+github-actions[bot]@users.noreply.github.com' \
      commit --quiet -m "chore: sync Gitee master $(date -u +%Y-%m-%dT%H:%M:%SZ) [skip ci]"
  git push --quiet --force origin HEAD:refs/heads/master
  echo "master updated to $(git rev-parse --short HEAD)."
fi
