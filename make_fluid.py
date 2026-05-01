import os
import re

css_pattern = re.compile(r"(?<!\()max-width:\s*(1[1-9]\d{2}px|2000px)")
html_pattern = re.compile(r"max-w-(5xl|6xl|7xl|8xl|\[1[1-9]\d{2}px\])")

for root, _, files in os.walk("."):
    if ".git" in root or "node_modules" in root: continue
    for f in files:
        if f.endswith(".css") and "css/theme" in root:
            path = os.path.join(root, f)
            with open(path, "r", encoding="utf-8") as file:
                content = file.read()
            
            new_content = css_pattern.sub(r"max-width: 100%", content)
            if new_content != content:
                print(f"Updated CSS: {path}")
                with open(path, "w", encoding="utf-8") as file:
                    file.write(new_content)
                    
        elif f.endswith(".aspx") or f.endswith(".master"):
            path = os.path.join(root, f)
            try:
                with open(path, "r", encoding="utf-8") as file:
                    content = file.read()
            except UnicodeDecodeError:
                continue
                
            new_content = html_pattern.sub(r"max-w-full", content)
            if new_content != content:
                print(f"Updated HTML: {path}")
                with open(path, "w", encoding="utf-8") as file:
                    file.write(new_content)

print("Done")
