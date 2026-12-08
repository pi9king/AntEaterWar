"""SessionStart hook: point Claude at the anteaterwar-session skill.

Ported from the anteater project on 2026-12-09 (Docs/가이드/개발규칙.md section 8).
- startup / clear: follow the skill's start procedure before the first reply.
- compact: the conversation was summarized, so re-read the session memo.
- resume: nothing (the session already went through its start).
Output is JSON with ASCII escapes so the Windows console encoding cannot garble the Korean text.
"""
import json
import sys
from pathlib import Path

try:
    source = json.loads(sys.stdin.read() or "{}").get("source", "startup")
except ValueError:
    source = "startup"

memo = Path(__file__).resolve().parents[2] / "Docs" / "계획" / "세션메모.md"

if source == "compact":
    if not memo.exists():
        sys.exit(0)
    text = ("대화가 요약됐다. Docs/계획/세션메모.md를 다시 읽고 이어 간다. "
            "끝낸 할 일은 결과를 Docs의 담당 문서에 남기고 세션메모에서 지운다. "
            "작업이 늘면 세션메모에 더하고, 마무리는 anteaterwar-session 스킬의 '마무리' 절차를 따른다.")
elif source in ("startup", "clear"):
    text = ("세션 시작: 첫 응답 전에 anteaterwar-session 스킬(.claude/skills/anteaterwar-session/SKILL.md)의 '시작' 절차를 따른다. "
            "사용자의 첫 메시지가 작업 요청이면 그 작업을 이번 작업으로 보고 묻지 않는다. "
            "첫 메시지가 짧은 질문 하나뿐이면 먼저 답하고, 시작 절차는 짧게 거친다.")
    if memo.exists():
        text += " 이전 세션이 넘긴 할 일은 Docs/계획/세션메모.md에 있다."
    else:
        text += " Docs/계획/세션메모.md가 없다(커밋하지 않는 파일이다). 스킬에 있는 형식대로 새로 만든다."
else:
    sys.exit(0)

print(json.dumps({"hookSpecificOutput": {"hookEventName": "SessionStart", "additionalContext": text}}))
