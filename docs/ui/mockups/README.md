# Sonder UI 图稿交付说明

本目录是 `docs/superpowers/specs/2026-07-11-sonder-ui-design.md` 的视觉执行基准。实现 AI 应同时读取规格文档与这些 PNG，不得只依据文字自行发明布局。

## 图稿清单

| 文件 | 对应状态 | 实现重点 |
|---|---|---|
| `png/01-main-menu.png` | 主菜单 | 左侧漂浮扉页、实时场景背景、无盒框文字菜单 |
| `png/02-exploration-hud.png` | 探索 HUD | 默认无 HUD，人物感知范围内才显示暖光与交互纸片 |
| `png/03-fragment-capture.png` | 碎片捕捉 | 三类碎片围绕人物分布，背景降饱和但仍可辨认 |
| `png/04-arrangement-board.png` | 碎片编排 | 大幅漂浮纸页、圆形碎片节点、暖橘铅笔连线 |
| `png/05-insight-narration.png` | 顿悟旁白 | 回到现实场景，中央克制旁白与暖色光晕 |
| `png/06-city-star-map.png` | 城市星图 | 深夜蓝绿画布、人物星点、关系线与交集文字 |
| `png/07-pause-menu.png` | 暂停菜单 | 居中窄纸页、标准纵向菜单、背景轻度失焦 |
| `png/08-settings-and-saves.png` | 设置与存档 | 分页纸页、三套滤镜、滑杆与记忆栏位 |

指针与情境准星的透明 SVG 资产位于 `assets/ui/pointer-crosshair/`，状态与动画规则见 `docs/superpowers/specs/2026-07-12-pointer-crosshair-design.md`。

## 执行约束

- PNG 的画布比例固定为 16:9，基准尺寸 1280×720。
- 实际实现必须使用 Godot 响应式锚点，不得写死为单一分辨率。
- 背景图仅用于表达目标画风和遮罩关系，不是应直接打包进游戏的最终资产。
- 米白纸页、深夜蓝绿、鼠尾草绿和暖橘色是共享视觉语言。
- 暖橘色只用于选中、交互、记忆焦点和已确认连接。
- 所有文字内容以规格文档和游戏数据为准；图稿中的文字仅为真实排版样例。
- 不得添加常驻准星、小地图、任务列表、资源条或高饱和红色错误状态。

## 可编辑源文件

- `sonder-ui-mockups.fragment.html`：八个界面状态的可编辑视觉源。
- `render-screenshots.cjs`：从源文件重新生成八张 PNG。
- `assets/subway-style-reference.png`：用户提供的画风参考图。

重新渲染：

```bash
NODE_PATH=/Users/marvinhjia/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules \
  /Users/marvinhjia/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/bin/node \
  docs/ui/mockups/render-screenshots.cjs
```
