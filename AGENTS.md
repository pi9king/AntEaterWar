# AntEaterWar

프로젝트 개요는 [CLAUDE.md](CLAUDE.md), 개발 기준은 [개발규칙](Docs/가이드/개발규칙.md)을 따른다.

- 새 세션과 대화를 초기화한 뒤에는 [anteaterwar-session](.agents/skills/anteaterwar-session/SKILL.md)의 시작 절차를 따른다. 첫 메시지에 작업이 있으면 그 요청으로 진행한다. 짧은 질문에는 먼저 답한다.
- 대화가 요약되면 [세션메모](Docs/계획/세션메모.md)를 다시 읽고 진행 중인 작업을 이어 간다.
- 사용자가 세션 마무리를 요청하면 같은 스킬의 마무리 절차를 따른다.
