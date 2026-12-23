# Release notes

## 1.1.14 (2026-12-23)

- Fixed **Resubmit** and **Resubmit all** failing on partitioned queues and topics with "Batching brokered messages with distinct SessionId or PartitionKey is not supported". Messages are now batched per session/partition key.

## 1.1.13 (2026-12-23)

- **Resubmit all:** on a dead-letter (or transfer dead-letter) queue, a new **Resubmit all** button moves every message back to its queue or topic in batches. There's no need to peek and select them first, and there's no 5,000-message limit. Messages that are dead-lettered again while it runs are left alone.

## 1.1.12 (2026-12-06)

- Fixed creating a queue, topic or subscription (and saving an entity's settings) closing the app when **User metadata** was left blank. Invalid settings now show an error in the dialog instead.

## 1.1.11 (2026-12-02)

- **Name tabs:** right-click a tab › **Set name** (or click the pencil in the vertical list) to give it a label, shown in bold above the entity, to tell tabs apart. Enter saves and Esc cancels. Names are just for this session and are included in the tab filter.
- **Open tab counts:** queues, topics, subscriptions and namespaces in the explorer show a bubble with how many tabs are open on them.
- **Tabs below the namespaces:** a new **Tab position** puts the tab list under the explorer, with a splitter to resize it. The height is remembered.
- **Duplicate:** right-click a tab › **Duplicate** opens another tab on the same entity (and DLQ) next to it.
- **Open tabs:** a new button next to **Tab position** (and right-click a tab › **Open tabs**) lists every open tab with its name, entity, DLQ marker and namespace; click one to switch to it.

## 1.1.10 (2026-12-01)

- Fixed the message JSON viewer (and other dialogs with a code editor) going blank down the left side after scrolling when the window is large or maximised.

## 1.1.9 (2026-12-01)

- **Vertical tabs:** entity tabs can be listed down the **left** or **right** of the window instead of along the top, which makes lots of tabs much easier to find. Choose it from the new **Tab position** button at the end of the tab strip (or in the list's header), or right-click a tab › **Tab position**. The list shows each tab's group colour, topic and namespace and a DLQ badge; click to switch, middle-click or × to close, drag to reorder, and drag its edge to resize. The position and width are remembered.
- The left/right tab list has a **filter** box, like the explorer search: type to narrow the list by name, topic, namespace or group (try "dlq"). Enter switches to the first match and Esc clears.
- **Ctrl+Tab** and **Ctrl+Shift+Tab** move to the next and previous tab, wrapping round at either end.
- With tabs on top, the selected tab now uses a brighter group colour so it stands out, as it does in the vertical list.

## 1.1.8 (2026-11-30)

- The message JSON viewer's **Maximise** / **Restore** button sits in the top-right corner as a flat caption button, where Windows puts it.

## 1.1.7 (2026-11-30)

- Refreshing a queue, topic or subscription updates its row in place, so the explorer keeps its scroll position and expanded nodes. Refreshing a topic adds or removes changed subscriptions without touching the rest of the tree.

## 1.1.6 (2026-11-30)

- Refreshing a queue, topic or subscription while searching keeps the explorer's expanded nodes open instead of collapsing the branch.

## 1.1.5 (2026-11-30)

- Deleting a queue, topic or subscription removes it from the explorer in place, so you keep your scroll position and expanded nodes instead of the namespace reloading.
- The message JSON viewer has a **Maximise** button to fill the window, so more of the message is visible.
- Hovering over **Latest** explains how Sbzilla finds the newest messages.

## 1.1.4 (2026-11-27)

- **Latest** peeks the most recent messages, newest first. **Next** then continues with older messages. Works for dead-letter queues and session-enabled entities too.

## 1.1.3 (2026-11-27)

- **About** uses a wider, side-by-side layout so the artwork, information, keyboard shortcuts and update buttons fit without scrolling in normal-sized windows. Release notes also use the wider dialog.

## 1.1.2 (2026-11-26)

- **Search** now lists matching queues, topics and subscriptions even when the namespace's own name also matches (e.g. "baltic" in aimcbalticrs). Namespaces whose name matches are loaded automatically, so this works straight after starting.
- Search waits until you pause typing (400 ms) before filtering; Enter and Down apply it immediately.

## 1.1.1 (2026-11-26)

- Double-clicking a message shows the whole message as JSON (body and properties) in a syntax-highlighted viewer. Previously only the first line appeared.

## 1.1.0 (2026-11-26)

- **Favourites**: right-click a queue, topic or subscription and choose **Add to favourites** to pin it in a **Favourites** folder at the top of its namespace.
- **Read-only groups** are now also enforced in Sbzilla's core: sending, resubmitting, deleting, purging and editing are refused for those namespaces even if a button were left enabled.
- **Refresh one item**: right-click a queue, topic or subscription and choose **Refresh** to update just its counts (a topic also reloads its subscriptions).
- **Send** and **Edit & resend** now show the whole message body in a syntax-highlighted editor. Previously only the first line of a formatted JSON body appeared.
- Scroll bars sit beside the message list, property, subscription and rule lists and the body editor instead of over their contents, as in sqlZilla.
- The message list's columns now start at the left edge instead of being centred in wide windows.

## 1.0.1 (2026-11-26)

- **Message bodies** are syntax-highlighted for JSON and XML. Press **Ctrl+F** in the body to find text: every match is highlighted, and Enter / F3 step through them.

## 1.0.0 (2026-11-26)

- First release.
- **Namespace explorer** with colour-coded groups (Production, Develop, Read-only…) as top-level branches; queues, topics and subscriptions show live active / dead-letter counts. Search filters groups, namespaces and loaded entities.
- **Sign-in** with a shared access connection string (namespace or entity scoped), interactive Entra ID through the Windows account broker, `DefaultAzureCredential` (Azure CLI, Visual Studio, managed identity…) or a service principal. Optional AMQP over WebSockets.
- **Peek** messages from the active, dead-letter and transfer dead-letter queues, including session-enabled entities; filter peeked messages; view bodies (JSON/XML pretty-printed, hex for binary) and all system and application properties.
- **Send** messages with any properties, scheduled enqueue, sessions and multiple copies (`{n}` and `{guid}` placeholders); **edit & resend** an existing message.
- **Resubmit** dead-lettered messages (optionally removing the originals), **delete** selected messages and **purge** a queue.
- **Create, edit and delete** queues, topics and subscriptions; manage subscription **rules** (SQL, correlation, true/false filters and actions).
- **Read-only groups** allow browsing and peeking but block every change.
- Copy or save messages as JSON; open tabs are restored on restart.
