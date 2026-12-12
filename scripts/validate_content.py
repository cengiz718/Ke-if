import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
modules = json.loads((root / "Content/modules.json").read_text(encoding="utf-8"))
activities = json.loads((root / "Content/activities.sample.json").read_text(encoding="utf-8"))
schema = json.loads((root / "Content/activity.schema.json").read_text(encoding="utf-8"))

assert len(modules["modules"]) == 20, "Expected exactly 20 learning modules"
module_ids = {m["id"] for m in modules["modules"]}
seen = set()
for activity in activities["activities"]:
    missing = [key for key in schema["required"] if key not in activity]
    assert not missing, f'{activity.get("id")}: missing {missing}'
    assert activity["id"] not in seen, f'Duplicate activity id: {activity["id"]}'
    seen.add(activity["id"])
    assert activity["moduleId"] in module_ids, f'{activity["id"]}: unknown module'
    assert activity["offline"] is True, f'{activity["id"]}: must be offline'
    assert 3 <= activity["ageMin"] <= activity["ageMax"] <= 7
    assert activity["gameType"] in schema["properties"]["gameType"]["enum"]
print(f"OK: {len(module_ids)} modules, {len(seen)} sample activities")
