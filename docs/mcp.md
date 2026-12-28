---
title: "specht-mcp"
description: "The local MCP server that runs the repository's pinned specht: client configuration, the tools it offers, and how to restore, pin and update the tool it runs"
type: reference
---

# MCP

`specht-mcp` is a local MCP server that speaks over standard input and output
and runs the repository's pinned `specht`, relaying what it prints. It opens no
port, makes no outbound call, writes nothing itself and never restores or
installs a tool; the .NET SDK is needed to run it. It finds `dotnet` and a global
`specht` in its own folder and in the folders `PATH` lists by full path, not by a
relative one. The one command it runs that
writes is `mint`, for a type that [counts in sequence](configuration.md#numbers-in-sequence).

## Install

```sh
dotnet tool install specht.mcp --prerelease           # local tool manifest, runs as dotnet specht-mcp
dotnet tool install --global specht.mcp --prerelease  # on PATH, runs as specht-mcp
```

`specht-mcp --help` lists its options. The one option, `--root <DIR>`, names
the repository root to answer for, which also bounds the
[`root` of a call](#tools); it defaults to the working directory, and a
client may start the server in another directory, so name the root; `.` is
relative to where the client starts it.

## Client configuration

A client starts the server from one entry. Through the local tool manifest:

```json
{
  "mcpServers": {
    "specht": {
      "command": "dotnet",
      "args": ["specht-mcp", "--root", "."]
    }
  }
}
```

From a global install:

```json
{
  "mcpServers": {
    "specht": {
      "command": "specht-mcp",
      "args": ["--root", "."]
    }
  }
}
```

Where a client reads its configuration from is the client's own documentation.

The server turns .NET CLI telemetry off in every `dotnet` it starts; the `dotnet`
a client starts follows the client's own environment, where
`DOTNET_CLI_TELEMETRY_OPTOUT=1` turns it off.

The server speaks protocol revision 2026-07-28 and, for a client that opens with
`initialize`, revisions 2025-11-25, 2025-06-18, 2025-03-26 and 2024-11-05. An
`initialize` naming 2026-07-28, or a later revision, is refused with an error
naming it as having no handshake; 2026-07-28 is discovered through
`server/discover`. One earlier than 2024-11-05 is answered with 2025-11-25.

## Tools

Each tool runs one `specht` command on the root and returns its output
unchanged; the shape of the answer is that command's, in
[Command line](cli.md).

Every tool takes an optional `root`, the folder to answer for. Without it the
server's own root answers. A relative `root` is read from the server's root; a full
path is allowed. The folder must exist and, once links are followed, be the
server's root or a folder beneath it. Otherwise the call fails and nothing runs.
The `specht` pinned for that folder is the one that runs. The arguments of an
`explain` call for a folder `packages/api`:

```json
{ "rule": "SPEC4004", "root": "packages/api" }
```

### `check`

Serves `specht --json`: the verdict for the whole tree. Optional `schemaSource`
(`embedded` or `disk`) is `--schema-source`, and `strict` (true) is `--strict`.

### `explain`

Serves `specht --explain <rule>`: the page of one rule for the pinned schema
version. `rule` is required, such as `SPEC4004`.

### `rules`

Serves [`specht rules --json`](cli.md#specht-rules): the rules of the pinned
schema version. It takes only `root`.

### `manifest`

Serves [`specht manifest --json`](cli.md#specht-manifest): the manifest in
effect. Optional `defaults` (true) is `--defaults`.

### `facts`

Serves [`specht facts [<path>] --json`](cli.md#specht-facts): what each
specification holds, its claims, constraints and open questions among them.
Optional `path` is `<path>`, a specification or a directory relative to the root.

### `trace`

Serves [`specht trace --json`](cli.md#specht-trace): claim coverage, each claim
with its scenarios and the tests its row names. It takes only `root`.

### `mint`

Serves [`specht mint <type> [--feature <dir>]`](cli.md#specht-mint): one new id
for a type the manifest opts in, by `ids.<type>.mint` from schema `0.4.0`. `type` is required, such as `adr`; optional
`feature`, the Feature's folder, is `--feature`. For a type opted in to the
`sequence` strategy each call reserves the number it answers with, so the tool
is not declared read-only.

## Restore the tool

The nearest local tool manifest at or above the root, `.config/dotnet-tools.json`,
pins `specht.tool`.
The server never restores it. A pin that is not restored fails a call with an
error naming `specht.tool` and the pinned version. Restore it, then call again:

```sh
dotnet tool restore
```

## Pin the tool

The server runs the `specht` the root's local tool manifest pins. With no pin it
runs the global `specht` and reports beside the answer that it is unpinned; with
neither, a call fails. Pin the version the repository chose:

```sh
dotnet new tool-manifest          # once, if the repository has none
dotnet tool install specht.tool   # records the version in .config/dotnet-tools.json
```

The command `specht` must be the pinned package's. A call fails, and no `specht`
runs, when a local tool manifest lists another package that supplies `specht`
before `specht.tool`, when the `specht.tool` entry does not list the command
`specht`, or when a manifest cannot be read. Manifests are read from the root up,
each from its first entry down. To fix it, do one of these:

- Remove the other package, or its `specht` command, from the manifest.
- List `specht.tool`, with the command `specht`, first in that manifest or in one
  nearer the root.
- Repair the manifest that cannot be read.

## Update the tool

The server runs a `specht.tool` of `0.7.1` or later. An older one fails a call
with an error naming that minimum. A pinned tool is judged by the version the pin
names, and an older one is not run. A global tool is judged by the version it
states, and an older one is run for nothing but that. Update it:

```sh
dotnet tool update specht.tool            # the pinned tool
dotnet tool update --global specht.tool   # the global tool
```
