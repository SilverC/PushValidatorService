# Upstream source and portable adaptations

This package adapts the deslop skill from **OpenClaw Enterprise** at commit
`685e898d92f22147ce453b0750aeb7fd623fa989`. The table records the original source files before
adaptation; the skill and readability guide have the changes listed below.

| Source file | Git blob SHA | SHA-256 |
| --- | --- | --- |
| [.agents/skills/deslop/SKILL.md](https://github.com/openclaw/openclaw-enterprise/blob/685e898d92f22147ce453b0750aeb7fd623fa989/.agents/skills/deslop/SKILL.md) | `f65dac4d8d4f9657956a342ba697b70fe8d45dad` | `f787027c3c4167131a51bc1635357225522a631a14fa76d2f134f89b7264ceb5` |
| [docs/contributing/readable-code.md](https://github.com/openclaw/openclaw-enterprise/blob/685e898d92f22147ce453b0750aeb7fd623fa989/docs/contributing/readable-code.md) | `48bfca426fbc9510481f2df1fc600c519d31a19b` | `c28ee5be3ce771bfbbf5092f98fa8d50f8c3d8472f0089db4b0f998dcc15727c` |
| [LICENSE](https://github.com/openclaw/openclaw-enterprise/blob/685e898d92f22147ce453b0750aeb7fd623fa989/LICENSE) | `ae5a69f72611ccc093b2e097805395572938d2f7` | `caf80e46bf56bd94d7331f30d5053892212ebd03d760a680b867f6dbfdc20d7b` |
| [.agents/skills/LICENSE.openclaw](https://github.com/openclaw/openclaw-enterprise/blob/685e898d92f22147ce453b0750aeb7fd623fa989/.agents/skills/LICENSE.openclaw) | `ebaebf7c416761a32f932ad70ebe5d1d2e214f68` | `73571b25326281d369087f469842c02444fe39faaecebda4d82ed21ff3a1c29d` |

Enterprise's [developer-skills provenance](https://github.com/openclaw/openclaw-enterprise/blob/685e898d92f22147ce453b0750aeb7fd623fa989/docs/testing/developer-skills.md#provenance-and-updates)
identifies its earlier OpenClaw source as commit
`4490500902033a1673aed8f42299c232d4b5696f`.

## Portable adaptations

- Scope the description to the current repository before review or completion; follow
  nearby code and local repository instructions instead of Enterprise style anchors.
- Refer to requested independent review without requiring the separate autoreview skill.
- Use the repository's required checks and proportional verification instead of
  Enterprise-specific testing commands; retain `git diff --check`.
- Keep the deferred-work TODO preservation instruction without its Enterprise-only link.
- Bundle the readability guide, add a contents list, and pin its two repository-relative
  links to the upstream commit. Its TypeScript/OCE examples are illustrative; local
  language, style, and validation rules govern.
- Replace the provenance link with this record. Preserve the core cleanup checklist,
  behavior-neutral scope, security boundaries, and useful integration-test comments.

The [Enterprise MIT license](../LICENSE.openclaw-enterprise) and inherited
[OpenClaw MIT license](../LICENSE.openclaw) are retained verbatim. Review upstream
changes and these adaptations together when updating the package.
