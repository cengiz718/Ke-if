import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
modules_doc = json.loads((root / "Content/modules.json").read_text(encoding="utf-8"))
sample_doc = json.loads((root / "Content/activities.sample.json").read_text(encoding="utf-8"))
schema = json.loads((root / "Content/activity.schema.json").read_text(encoding="utf-8"))

module_ids = {m["id"] for m in modules_doc["modules"]}
assert len(module_ids) == 20, f"Expected 20 modules, got {len(module_ids)}"

# Keep the legacy sample file schema-checked, but do not count it as shipped app content.
for activity in sample_doc["activities"]:
    missing = [key for key in schema["required"] if key not in activity]
    assert not missing, f'{activity.get("id")}: sample missing {missing}'

all_activities = []
all_prompts = set()
variant_counts = {}
prompt_by_topic = {}
for module_id in sorted(module_ids):
    path = root / "Content" / "activities" / f"{module_id}.json"
    assert path.exists(), f"Missing activity file: {path}"
    document = json.loads(path.read_text(encoding="utf-8"))
    assert document["moduleId"] == module_id, f"Wrong module id in {path}"
    assert len(document["activities"]) == 50, f"{module_id}: expected 50 activities"

    for activity in document["activities"]:
        missing = [key for key in schema["required"] if key not in activity]
        assert not missing, f'{activity.get("id")}: missing {missing}'
        activity_id = activity["id"]
        assert activity["moduleId"] == module_id, f"{activity_id}: wrong module"
        assert activity["offline"] is True, f"{activity_id}: offline flag must be true"
        assert 3 <= activity["ageMin"] <= activity["ageMax"] <= 7, f"{activity_id}: invalid age range"
        assert activity["ageMin"] == max(3, activity["difficulty"] + 2), f"{activity_id}: age gate does not match difficulty"
        assert activity["gameType"] in schema["properties"]["gameType"]["enum"], f"{activity_id}: invalid game type"
        assert isinstance(activity["assetIds"], list), f"{activity_id}: assetIds must be a list"

        # Every shipped record must be a genuinely answerable, locally playable quiz.
        assert activity.get("contentStatus") == "playable-quiz", f"{activity_id}: not marked playable"
        assert activity.get("interactionMode") == "multiple-choice", f"{activity_id}: unsupported interaction"
        assert isinstance(activity.get("prompt"), str) and len(activity["prompt"].strip()) >= 5, f"{activity_id}: missing prompt"
        choices = activity.get("choices")
        assert isinstance(choices, list) and len(choices) == 3, f"{activity_id}: exactly 3 choices required"
        assert all(isinstance(choice, str) and choice.strip() for choice in choices), f"{activity_id}: empty choice"
        assert len({choice.strip().casefold() for choice in choices}) == 3, f"{activity_id}: duplicate choices"
        answer_index = activity.get("correctChoiceIndex")
        assert isinstance(answer_index, int) and 0 <= answer_index < 3, f"{activity_id}: invalid answer key"
        assert isinstance(activity.get("hint"), str) and activity["hint"].strip(), f"{activity_id}: missing hint"
        assert activity["learningObjective"].strip(), f"{activity_id}: missing learning objective"
        assert activity["instruction"].strip(), f"{activity_id}: missing instruction"
        topic_id = activity_id.rsplit("-", 1)[0]
        variant_counts[topic_id] = variant_counts.get(topic_id, 0) + 1
        prior_prompt = prompt_by_topic.setdefault(topic_id, activity["prompt"].strip())
        assert prior_prompt == activity["prompt"].strip(), f"{topic_id}: variants must share the authored topic question"
        all_prompts.add(activity["prompt"].strip())
        all_activities.append(activity)

seen = set()
for activity in all_activities:
    activity_id = activity["id"]
    assert activity_id not in seen, f"Duplicate activity id: {activity_id}"
    seen.add(activity_id)

target = modules_doc["activityTarget"]
assert len(all_activities) == target == 1000, f"Activity target mismatch: {len(all_activities)}/{target}"
assert len(all_prompts) == 200, f"Expected 200 distinct topic questions, found {len(all_prompts)}"
assert len(variant_counts) == 200, f"Expected 200 topic groups, found {len(variant_counts)}"
assert all(count == 5 for count in variant_counts.values()), "Each topic must have exactly five activity variants"

print(f"OK: {len(module_ids)} modules, {len(all_activities)} playable offline quiz activities")
print(f"OK: {len(all_prompts)} distinct topic questions, 5 variants each, 3 answer choices and answer key per activity")
print("NOTE: all 1,000 activities use the shared multiple-choice engine; 11 game-type labels are curriculum themes, not separate mechanics yet.")
