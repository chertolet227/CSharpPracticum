# Git notes

## Task 15 — Basic git

### Commands

```powershell
git --version
git rev-parse --show-toplevel
git remote -v
git branch --show-current
git status
git init
git merge --no-ff level-1 -m "feat: task 15 - merge level 1"
git merge feature/git-basics
git status
git add README.md
git diff --cached --check
git commit -m "fix: task 15 - resolve README conflict"
git --no-pager log --graph --oneline --all
```

### Output (git log --graph --oneline --all)

*   947cee0 (HEAD -> main) fix: task 15 - resolve README conflict
|\
| * ec2ee43 (origin/feature/git-basics, feature/git-basics) и docs: task 15 - mark menu as tested
* | 940222b docs: task 15 - note level 1 completion
|/
*   fb463d3 feat: task 15 - merge level 1
|\
| * 0479cdf (origin/level-1, level-1) feat: task 02 - add primitives feat: task 03 - add calculator feat: task 04 - add even odd feat: task 05 - add multiplication table feat: task 06 - add digit sum feat: task 07 - add reverse string feat: task 08 - add fizz buzz feat: task 09 - add array stats feat: task 10 - add sorting feat: task 11 - add matrix diagonal feat: task 12 - add palindrome feat: task 13 - add word counter feat: task 14 - add age feat: task 15 - add git basics menu entry
| * b800a72 feat: task 01 - print greeting and date
|/
* 96ba2c8 (origin/main, origin/HEAD) docs: task 15 - add progress table and notes
* 7cc4ae0 feat: task 01 - set up console menu
* 6409e7f  chore: add gitignore and editorconfig.
* 5f1c460 Create CSharpPracticum.slnx

### What I learned

В ходе выполнения задания я научился работать с 
локальными и удалёнными репозиториями Git, создавать 
коммиты, создавать ветки и переключаться между ними.

Выполнил слияние веток level-1 и main, создал 
дополнительную ветку feature/git-basics и 
смоделировал конфликт в файле README.md.

Научился самостоятельно разрешать конфликты слияния,
просматривать историю коммитов и отправлять изменения 
в удалённый репозиторий GitHub.

Также разобрался в различиях между операциями 
Commit, Push, Pull и Merge.

## Task 35 — Branches & PR

### Commands

```powershell
git check-ignore -v bin/test.dll obj/test.txt .vs/test demo.user
git merge --no-ff level-2 -m "feat: task 35 - merge level 2"
git --no-pager log -3 --oneline
git rev-list --count main..HEAD
git rebase -i HEAD~3
git --no-pager log --oneline -5
git rev-list --count main..HEAD
git merge --no-ff feature/rebase-demo -m "docs: task 35 - merge rebase demo"
```

### PR link

https://github.com/chertolet227/CSharpPracticum/pull/1

### Rebase result

До объединения коммитов:

лог пропал остался только
63a72ce (HEAD -> feature/rebase-demo) docs: task 35 - check 3.

После объединения коммитов:

7fb5e6c (HEAD -> feature/rebase-demo)  docs: task 35 - combine three checks
28e3717 (origin/main, origin/HEAD, main) Merge pull request #1 from chertolet227/feature/task-35
f51eaaf (origin/feature/task-35, feature/task-35) docs: task 35 - describe params check
2ee91e6  docs: task 35 - add menu checks section
c070a08 feat: task 35 - merge level 2

### What I learned

В ходе выполнения задания я научился создавать
Pull Request, работать с ветками, использовать
Conventional Commits и выполнять интерактивный rebase.

Разобрался в назначении файлов .gitignore и .editorconfig.
На практике изучил операцию squash, объединив три
коммита в один с сохранением внесённых изменений.
