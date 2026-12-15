This is a prototype solution containing a class called ToolConflictAnalyzer, which reviews tool descriptions for exploits and collisions.

Theoretically, this could be used by a harness the first time it sees a unique set of instructions and tools list descriptions.

This prototype reviews a complete Responses API call, where tool descriptions and agent instructions are in the same JSON submission. It is assumed the harness has assembled all the relevant OpenAPI, A2A, and MCP tools into one submission.

A harness might also implement a model-neutral format for reviewing instructions and tools.
