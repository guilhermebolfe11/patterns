const { readdirSync } = require('node:fs');
const path = require('node:path');
const { spawnSync } = require('node:child_process');

const root = path.resolve(__dirname, '..');
const examples = [];

function findExamples(directory) {
  for (const entry of readdirSync(directory, { withFileTypes: true })) {
    if (entry.isDirectory()) {
      if (entry.name !== 'node_modules') {
        findExamples(path.join(directory, entry.name));
      }
    } else if (entry.name === 'main.ts') {
      examples.push(path.join(directory, entry.name));
    }
  }
}

findExamples(root);
examples.sort();

for (const example of examples) {
  const relativePath = path.relative(root, example);
  console.log(`Running ${relativePath}`);
  const result = spawnSync(
    process.execPath,
    ['--import', 'tsx', relativePath],
    { cwd: root, stdio: 'inherit' }
  );

  if (result.error) {
    console.error(`Could not run ${relativePath}: ${result.error.message}`);
    process.exit(1);
  }
  if (result.status !== 0) {
    process.exit(result.status || 1);
  }
}

if (examples.length === 0) {
  console.error('No TypeScript main.ts examples were found.');
  process.exit(1);
}
