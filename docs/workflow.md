# Git workflow (Quy trình làm việc với Git)

ShopStock uses a light Git Flow: short branches for each task, an integration branch `develop` where finished work is tested together, and `main` for releases. Every change reaches `develop` and `main` through a pull request that CI must pass.

## 1. Branches (Các nhánh)

```mermaid
gitGraph
    commit id: "v0.1.0"
    branch develop
    checkout develop
    branch feature/12-jwt-login
    checkout feature/12-jwt-login
    commit id: "feat: sign in"
    commit id: "test: sign in"
    checkout develop
    merge feature/12-jwt-login id: "squash #12"
    branch feature/15-products
    checkout feature/15-products
    commit id: "feat: products"
    checkout develop
    merge feature/15-products id: "squash #15"
    checkout main
    merge develop id: "Release v0.2.0" tag: "v0.2.0"
```

| Branch | Tên (VI) | Purpose | Gets changes from | Protected |
| --- | --- | --- | --- | --- |
| `main` | Nhánh phát hành | What is released. Each merge is one version, tagged `vX.Y.Z`; deployed to production from M6 | Release PRs from `develop` only | Yes |
| `develop` | Nhánh tích hợp (nhánh test) | Finished work, tested together. Deployed to staging from M6 | PRs from short branches | Yes |
| `feature/<issue>-<name>` | Nhánh tính năng | One task: one user story or requirement | Its author | No, deleted after merge |
| `fix/…`, `docs/…`, `chore/…`, `refactor/…`, `test/…` | Nhánh sửa lỗi, tài liệu… | Same, for other kinds of work | Its author | No, deleted after merge |
| `hotfix/<name>` | Sửa gấp bản đã phát hành | An urgent fix to what is released | Branched from `main` | No |

Protected means: no direct push, no force push, a pull request is required and the CI checks must pass.

### Compared with "one branch per person" (So với "mỗi người một nhánh")

| One branch per person | Một nhánh mỗi người | One short branch per task | Một nhánh mỗi việc |
| --- | --- | --- | --- |
| Lives for the whole project, collects many unrelated changes | Sống cả dự án, gom nhiều việc | Lives 1–3 days, holds one change | Sống vài ngày, một việc |
| Conflicts pile up, then hurt at once | Xung đột dồn lại | Conflicts are small, because the branch is young | Xung đột nhỏ |
| A pull request is too big to review; one feature cannot be reverted alone | PR quá lớn, không gỡ riêng được | One PR = one feature, easy to review and to revert | Dễ review, dễ gỡ |
| The branch name says who, not what | Tên nhánh nói ai làm | The branch name and the issue number say what | Tên nhánh nói làm gì |

## 2. Daily work (Làm việc hằng ngày)

```bash
# 1. Start from the latest develop
git switch develop
git pull
git switch -c feature/12-jwt-login

# 2. Work in small commits (see section 4 for messages)
git add -A
git commit -m "feat(auth): issue access and refresh tokens"

# 3. Before pushing, bring in what was merged meanwhile and fix conflicts on YOUR branch
git fetch origin
git rebase origin/develop        # or: git merge origin/develop
(cd backend && dotnet test)      # run from backend/, where global.json selects the test runner

# 4. Push and open a pull request into develop
git push -u origin feature/12-jwt-login        # after a rebase: git push --force-with-lease
```

Then on GitHub: open the PR **into `develop`**, fill in the template, wait for CI to pass, read your own diff once more, **squash and merge**, delete the branch.

Rebase rewrites your branch's own commits so they sit on top of `develop`. That is why a push after a rebase needs `--force-with-lease`. Only ever force-push your own short branch, never `develop` or `main`.

## 3. Releases (Phát hành)

At the end of each milestone:

1. Move the "Unreleased" items in `CHANGELOG.md` under the new version.
2. Open a PR **`develop` → `main`** named `Release vX.Y.Z – <milestone>`.
3. Merge it with **"Create a merge commit"**, not squash. A squash would give `main` a commit `develop` does not have, and the next release would conflict.
4. Tag and publish the release: `git tag vX.Y.Z` on `main`, then a GitHub Release with the changelog text.

| Milestone | Mốc | Version |
| --- | --- | --- |
| M0–M1 | Dựng khung, thiết kế CSDL | v0.1.0 |
| M2 | Đăng nhập và danh mục | v0.2.0 |
| M3 | Nhập hàng và tồn kho | v0.3.0 |
| M4 | Đơn bán | v0.4.0 |
| M5 | Web quản trị | v0.5.0 |
| M6 | Báo cáo và triển khai (first public MVP) | v1.0.0 |

Versions follow [Semantic Versioning](https://semver.org/): `MAJOR.MINOR.PATCH`.

Hotfix: branch `hotfix/<name>` from `main`, PR into `main`, tag a patch version (`v1.0.1`), then merge `main` back into `develop` so the fix is not lost.

## 4. Commit messages (Thông điệp commit)

[Conventional Commits](https://www.conventionalcommits.org/): `type(scope): summary`, summary in English, imperative, under 72 characters.

| Type | Loại (VI) | Use for | Example |
| --- | --- | --- | --- |
| `feat` | Tính năng | New behaviour | `feat(orders): reserve stock on confirm` |
| `fix` | Sửa lỗi | A bug fix | `fix(fifo): take the last units' exact value` |
| `test` | Kiểm thử | Tests only | `test(orders): 20 parallel confirms` |
| `docs` | Tài liệu | Docs only | `docs(adr): add ADR-0007` |
| `refactor` | Tái cấu trúc | Same behaviour, better code | `refactor(repos): extract paging` |
| `chore` | Việc vặt | Tooling, packages | `chore(deps): bump Npgsql to 10.0.5` |
| `ci` | CI | Workflows | `ci: run tests on pull requests` |

Scope is the module: `auth`, `products`, `warehouses`, `lots`, `orders`, `reports`, `db`, `web`…

## 5. Pull requests (Pull request)

- One PR = one issue. Link it in the description with `Closes #12`, so the issue closes when the PR is merged.
- Name the requirement IDs it delivers (FR, US, RULE).
- The template in `.github/pull_request_template.md` holds the checklist.
- CI must be green: build, tests (including integration tests on PostgreSQL), secret scan.

## 6. Issues and planning (Việc cần làm)

- One issue per user story or requirement, created from the templates in `.github/ISSUE_TEMPLATE/`.
- GitHub milestones match M2–M6; each issue belongs to one.
- A GitHub Project board (To do → In progress → In review → Done) shows the current state.

## 7. GitHub settings to switch on (Cài đặt trên GitHub)

| Setting | Cài đặt (VI) | Value |
| --- | --- | --- |
| Default branch | Nhánh mặc định | `develop`, so new PRs target it |
| Branch protection for `main` and `develop` | Bảo vệ nhánh | Require a PR; require the checks "Backend build and tests" and "Secret scan"; block force pushes and deletion |
| Merge buttons | Kiểu merge | Allow squash merge and merge commits; disable rebase merge |
| Automatically delete head branches | Tự xóa nhánh sau merge | On |
| Dependabot | Dependabot | Configured in `.github/dependabot.yml`; its PRs target `develop` |

The two required checks only appear in the branch protection list after CI has run at least once in the repository, so open the first PR before setting up protection.
(Hai check bắt buộc chỉ hiện trong danh sách bảo vệ nhánh sau khi CI đã chạy ít nhất một lần trong repo, nên hãy mở PR đầu tiên trước rồi mới bật bảo vệ nhánh.)
