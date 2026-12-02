# InisLand · 6번 프로젝트

판타지 중세 설원에서 마을을 개척하는 뱀서바이벌류 게임.

## 현재 권위 구현

이 저장소의 현재 게임은 Unity 2022.3.62f3 기반 설원 생존·마을 복구 게임입니다. `Assets/`, `Packages/`, `ProjectSettings/`가 실제 구현이며, 최근 캐릭터·마을·자동 전투·저장·튜토리얼·UI 개선을 포함합니다. `AGENTS.md`와 `docs/InisLand_기획서.md` 및 HTML에 현재 규칙과 검증 이력이 있습니다.

- Unity Hub에서 이 폴더를 Unity 2022.3.62f3으로 엽니다.
- Windows 공식 빌드: `IL6.EditorBuild.BuildScript.BuildWindows`.
- 결과 `Build/Windows/IL6.exe`는 같은 폴더의 Data/DLL/Mono 파일 전체와 함께 사용해야 합니다. EXE 한 개만 복사하면 실행되지 않습니다.
- 사용자 저장·Library·빌드/실행파일·임시 테스트 씬은 Git 전달 대상이 아닙니다.
- 2026-12-02 통합은 별도 복구 스냅샷의 최신 Unity 트리를 기준으로 기존 main 이력을 함께 보존합니다. 기존 main의 개발 설정과 웹 CI는 유지하며, 해당 CI의 npm 검사는 아래 프로토타입 전용으로 Unity 게임 검증을 대신하지 않습니다.

## 기존 웹 프로토타입 개발 환경

- Node 20+
- npm

## 스크립트

- `npm run dev` — Vite 개발 서버
- `npm run build` — 프로덕션 번들
- `npm run test` — 단위 테스트
- `npm run lint` — ESLint
- `npm run typecheck` — TypeScript 타입 검사

## 설계 문서

- 게임 설계서: `docs/superpowers/specs/2026-04-21-6il-game-design.md`
- 구현 플랜: `docs/superpowers/plans/`

## Credits

### Art Assets

- **LPC (Liberated Pixel Cup)** — characters, props, tiles
  - Licensed under CC-BY-SA 3.0 or GPL 3.0 (dual-licensed, choose either)
  - License text: https://creativecommons.org/licenses/by-sa/3.0/ or https://www.gnu.org/licenses/gpl-3.0.html
  - Contributor list: https://opengameart.org/content/lpc-collection
- **Kenney — UI Pack RPG Expansion** — HUD panels and icons (CC0)
  - https://kenney.nl/assets/ui-pack-rpg-expansion
- **Kenney — Particle Pack** — VFX sprites (CC0)
  - https://kenney.nl/assets/particle-pack
- **m3x6 font** by Daniel Linssen (OFL)
  - https://managore.itch.io/m3x6
