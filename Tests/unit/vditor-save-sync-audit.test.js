import { describe, expect, it } from 'vitest';
import fs from 'node:fs';
import path from 'node:path';

const repoRoot = path.resolve(__dirname, '../..');
const jsRoot = path.join(repoRoot, 'js');
const teacherRoot = path.join(repoRoot, 'teacher');

const scriptToPageMap = {
  'htmledit.js': 'htmledit.aspx',
  'problem.js': 'problem.aspx',
};

const saveHookFunctionMap = {
  'courseedit.js': 'syncEditorsBeforeSubmit',
  'problem.js': 'syncProblemContent',
};

function readFile(filePath) {
  return fs.readFileSync(filePath, 'utf8');
}

function getVditorScripts() {
  return fs.readdirSync(jsRoot)
    .filter((fileName) => fileName.endsWith('.js'))
    .filter((fileName) => readFile(path.join(jsRoot, fileName)).includes('new Vditor('))
    .sort();
}

function getTeacherPageForScript(scriptFile) {
  const mappedPage = scriptToPageMap[scriptFile] || scriptFile.replace(/\.js$/, '.aspx');
  return path.join(teacherRoot, mappedPage);
}

function getExpectedSyncFunction(scriptFile) {
  return saveHookFunctionMap[scriptFile] || 'syncContent';
}

function hasScriptReference(pageContent, scriptFile) {
  return pageContent.includes('../js/' + scriptFile);
}

function hasSaveHook(pageContent, syncFunctionName) {
  return pageContent.includes('OnClientClick="return ' + syncFunctionName + '();"')
    || pageContent.includes("OnClientClick='return " + syncFunctionName + "();'")
    || pageContent.includes('onclick="return ' + syncFunctionName + '();"')
    || pageContent.includes("onclick='return " + syncFunctionName + "();'");
}

function hasSyncFunction(scriptContent, syncFunctionName) {
  return scriptContent.includes('function ' + syncFunctionName + '(');
}

function hasVditorSaveBranch(scriptContent) {
  return (scriptContent.includes("currentEditor === 'vditor'") || scriptContent.includes('currentEditor === "vditor"'))
    && (
      scriptContent.includes('field.value = lastVditorMarkdown')
      || scriptContent.includes('mcontent.value = lastVditorMarkdown')
      || scriptContent.includes('ta.value = content')
      || scriptContent.includes('payload.value = content')
      || scriptContent.includes('field.value = syncState.fieldValue')
      || scriptContent.includes('mcontent.value = syncState.fieldValue')
    );
}

describe('teacher Vditor save sync audit - 教师端所有 Vditor 页面保存契约', () => {
  const scripts = getVditorScripts();

  it('finds the current teacher-side Vditor scripts to audit', () => {
    expect(scripts.length).toBeGreaterThan(0);
    expect(scripts).toContain('missionadd.js');
    expect(scripts).toContain('missionedit.js');
    expect(scripts).toContain('problem.js');
  });

  it('ensures every Vditor teacher page references its script and binds a save-time sync hook', () => {
    const issues = [];

    for (const scriptFile of scripts) {
      const scriptPath = path.join(jsRoot, scriptFile);
      const pagePath = getTeacherPageForScript(scriptFile);
      const syncFunctionName = getExpectedSyncFunction(scriptFile);

      if (!fs.existsSync(pagePath)) {
        issues.push(scriptFile + ': missing teacher page ' + path.basename(pagePath));
        continue;
      }

      const pageContent = readFile(pagePath);
      const scriptContent = readFile(scriptPath);

      if (!hasScriptReference(pageContent, scriptFile)) {
        issues.push(path.basename(pagePath) + ': missing script reference ../js/' + scriptFile);
      }

      if (!hasSaveHook(pageContent, syncFunctionName)) {
        issues.push(path.basename(pagePath) + ': missing save hook for ' + syncFunctionName + '()');
      }

      if (!hasSyncFunction(scriptContent, syncFunctionName)) {
        issues.push(scriptFile + ': missing function ' + syncFunctionName + '()');
      }
    }

    expect(issues).toEqual([]);
  });

  it('ensures each audited script writes Vditor content back to real submit fields', () => {
    const issues = [];

    for (const scriptFile of scripts) {
      const scriptPath = path.join(jsRoot, scriptFile);
      const scriptContent = readFile(scriptPath);

      if (!hasVditorSaveBranch(scriptContent)) {
        issues.push(scriptFile + ': missing Vditor save-back branch to real submit field');
      }
    }

    expect(issues).toEqual([]);
  });
});
