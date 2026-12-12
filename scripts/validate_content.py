import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
modules_doc = json.loads((root / "Content/modules.json").read_text(encoding="utf-8"))
sample_doc = json.loads((root / "Content/activities.sample.json").read_text(encoding="utf-8"))
schema = json.loads((root / "Content/activity.schema.json").read_text(encoding="utf-8"))

module_ids = {m["id"] for m in modules_doc["modules"]}
assert len(module_ids) == 20, f"Expected 20 modules, got {len(module_ids)}"

all_activities = list(sample_doc["activities"])
for module_id in sorted(module_ids):
    path = root / "Content" / "activities" / f"{module_id}.json"
    assert path.exists(), f"Missing activity file: {path}"
    document = json.loads(path.read_text(encoding="utf-8"))
    assert document["moduleId"] == module_id, f"Wrong module id in {path}"
    all_activities.extend(document["activities"])

seen = set()
for activity in all_activities:
    missing = [key for key in schema["required"] if key not in activity]
    assert not missing, f'{activity.get("id")}: missing {missing}'
    activity_id = activity["id"]
    assert activity_id not in seen, f"Duplicate activity id: {activity_id}"
    seen.add(activity_id)
    assert activity["moduleId"] in module_ids, f'{activity_id}: unknown module'
    assert activity["offline"] is True, f'{activity_id}: offline flag must be true'
    assert 3 <= activity["ageMin"] <= activity["ageMax"] <= 7, f'{activity_id}: invalid age range'
    assert activity["gameType"] in schema["properties"]["gameType"]["enum"], f'{activity_id}: invalid game type'
    assert isinstance(activity["assetIds"], list), f'{activity_id}: assetIds must be a list'
    if activity.get("contentStatus") == "text-draft":
        assert not activity["assetIds"], f'{activity_id}: draft should not claim linked assets'

target = modules_doc["activityTarget"]
assert len(all_activities) >= target, f"Activity target not reached: {len(all_activities)}/{target}"
print(f"OK: {len(module_ids)} modules, {len(all_activities)} unique activity records, target {target}")
print("NOTE: text-draft records are content drafts, not fully asset-backed playable activities.")
