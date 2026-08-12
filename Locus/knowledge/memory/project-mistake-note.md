---
id: kd_builtin_memory_project_mistake_note
type: memory
path: project-mistake-note.md
title: project-mistake-note
injectMode: full
summaryEnabled: false
commandEnabled: false
readOnly: false
aiMaintained: true
explicitMaintenanceRules: true
createdAt: 1785378194336
updatedAt: 1785385070878
---

# project-mistake-note

<!-- locus:maintain-rules:start -->
- Record only verified problems, rework causes, and avoidance steps
- Prioritize recurring pitfalls, constraints, regression points, and confirmed fixes
- Keep each entry short and focused on one lesson or constraint
- Keep the list within 20 items and merge duplicates regularly
- Remove outdated issues, non-reproducible issues, and unsupported guesses
<!-- locus:maintain-rules:end -->

<!-- locus:body:start -->
- 塔防中按波次频繁 `new GameObject`/`Destroy`，并为每次射击和死亡启动含 `WaitForSeconds` 的协程，会制造持续托管分配并触发增量 GC 尖峰；对高频实体使用预热对象池，动画改为无分配状态更新。
<!-- locus:body:end -->
