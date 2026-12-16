# Changelog

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 7.1.0

Update to the OPC Foundation Stack Version 2.0.4. The stack 2.0.3 and later ships only .NET 10.0, .NET 11.0 and
.NET 4.8 assemblies, and 2.0.4 fixes two high severity vulnerabilities in the packages the stack depends on.

### Breaking Changes

- .NET 9.0 and .NET 8.0 are no longer supported (both are end of life since 10 November 2026, and the stack has
  no assemblies for them anymore). The packages target .NET 10.0 and .NET 4.8. A .NET 11.0 application uses the
  .NET 10.0 assemblies. Stay on 7.0.x for .NET 9.0 or .NET 8.0.
- The stack 2.0.3 made `MonitoredItemNotification` and `EventFieldList` value types and removed their
  `Message`, `DiagnosticInfo` and `Handle` properties. The UaClient and UaServer sources follow upstream:
  - `MonitoredItem.SaveValueInCache(newValue, message, diagnosticInfo)` keeps the message and the diagnostic
    info with the cached value; `MonitoredItem.LastMessage` returns it.
  - `MonitoredItem.GetServiceResult(notification)` is now `GetServiceResult(notification, message,
    diagnosticInfo)`, and `GetServiceResult(notification, index)` is now `GetServiceResult(eventFields,
    message, index)`. The new `MonitoredItem.GetLastServiceResult()` returns the result of the last data change.
  - A notification handler can no longer cast `e.NotificationValue` with `as`; use
    `e.NotificationValue is MonitoredItemNotification notification` and `monitoredItem.LastMessage`.
  - The server queues events as `QueuedEvent` (event fields plus the event instance they came from):
    `IUaEventMonitoredItemQueue.Enqueue`/`Dequeue`, `IEventQueueHandler.QueueEvent`/`Publish`,
    `UaMonitoredItem.QueueEvent(QueuedEvent)` and the event `Publish` of `IUaMonitoredItem` use it. An
    `EventFieldList` converts to a `QueuedEvent` implicitly, so a durable queue that restores stored fields
    keeps working; see the DurableSubscription tutorial.
- `UaServerOperationContext.ClientUserId` (new member of `ISessionOperationContext`) returns the ClientUserId of
  OPC 10000-5 6.4.3: `null` for an anonymous user, the user name for a UserName token, otherwise the display
  name of the identity.
- The server no longer calls the obsolete, process wide `Nonce.SetMinNonceValue`. The session nonce length
  still comes from `SecurityConfiguration.NonceLength` of each server.

### Changes

- Moved to version 2.0.4 of the OPC Foundation .NET Standard stack, which needs the `Microsoft.Extensions.*`
  and `System.*` packages at 11.0.1 (Telemetry and Compliance 11.1.0) and `Microsoft.AspNetCore.*` 2.3.15 on
  .NET 4.8.
- Security: 7.0.2 depends on `System.Text.Json` 10.0.13, which has two known high severity vulnerabilities:
  [GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg) (CVE-2026-128145, .NET denial of
  service) and [GHSA-mr7c-36pq-2g89](https://github.com/advisories/GHSA-mr7c-36pq-2g89). The same advisory
  covers `Microsoft.Bcl.Cryptography` and `System.Formats.Cbor` 10.0.0 to 10.0.15 and 11.0.0, so stack 2.0.3 is
  affected too. Stack 2.0.4 depends on the patched 11.0.1 packages and pins `Microsoft.Bcl.Cryptography` 10.0.16.
  On .NET 10.0, also install the .NET 10.0.16 runtime or later.
- The HTTPS binding of the stack 2.0.4 aligns the WSS user token policies with the configured security policies
  (UA-.NETStandard#5311). Server and client fixes of the upstream `Opc.Ua.Server` and `Opc.Ua.Client` 2.0.3/2.0.4
  packages are not ported into the UaServer and UaClient sources by this release.

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 7.0.2

### Breaking Changes

- A server no longer starts with a Client licence. `UaStandardServer` now asks the licence gate for the server
  product when it starts; a Client licence throws `NotSupportedException` there. Server, Client and Server, and
  Client Gateway licences, and the evaluation licence, still start a server.
- Version 7 only accepts licences issued for version 7. Licences for version 5, 6 or 8, and old-format
  licences (issued before October 2025), are rejected. A 7.0 licence unlocks every 7.x release.

### Changes

- `LicenseHandler.CheckLicense(licenseData, productVersion, productType)` checks a licence against a product
  version and type without applying it, and returns the reasons when it is not valid. Use it to verify a licence
  before it is handed to a customer; the rules of earlier major versions are included, so it also answers
  whether a licence unlocks a 6.x release.

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 7.0.1

### Breaking Changes

- The reverse connect setting `ReverseConnectClient.MaxSessionCount` is no longer supported by the OPC
  Foundation stack 2.0.2 and is ignored, also when it is still in a configuration file. The
  `UaReverseConnectServer` now follows upstream (UA-.NETStandard#4863): a reverse connection is attempted
  whenever it is enabled and neither connecting nor rejected, independent of the number of sessions on the
  server. The `ReverseConnectProperty` constructor with `maxSessionCount` and the `MaxSessionCount` field are
  `[Obsolete]`; the `maxSessionCount` parameter of `AddReverseConnection` is ignored.
- The OPC Foundation stack 2.0.2 removed `Opc.Ua.Redaction.Redact`, `RedactionWrapper<T>`,
  `IRedactionStrategy`, `RedactionStrategies` and `SimpleRedactionStrategy`. The stack's log messages
  classify network addresses, certificates, identities, file paths and exception texts with
  `Microsoft.Extensions.Compliance` instead. An application that configures its own `ILoggerFactory` or
  generic host logging must call `EnableOpcUaRedaction()` (or `EnableRedaction()`) on the
  `ILoggingBuilder`; otherwise the stack logs `(null)` for these values. `DefaultTelemetry.Create(...)`
  and `AddOpcUa().AddLogging(...)` do this already. The UaClient, UaServer and UaConfiguration sources log
  the exception message where they used `Redact.Create` before.

### Changes

- Moved to version 2.0.2 of the OPC Foundation .NET Standard stack, which needs the
  `Microsoft.Extensions.*` and `System.*` packages at 10.0.13.
- Fixed: on .NET 4.8, a dropped connection could freeze the whole process for several seconds (the Known
  Issue of 7.0.0). The stack 2.0.2 contains the fix of
  [UA-.NETStandard#4981](https://github.com/OPCFoundation/UA-.NETStandard/issues/4981).
- The tutorial node managers are no longer packed. `SampleNodeManagers` and `ReferenceNodeManagers` both
  produced a `SampleCompany.NodeManagers` package, so the release packed the same file twice and failed;
  the 7.0.0 package was whichever of the two finished last. Copy the tutorial sources instead.

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 7.0.0

### Breaking Changes

- The NuGet package IDs no longer carry `UaSolutions`. Update your package references:

  | 6.x                                          | 7.0                              |
  |----------------------------------------------|----------------------------------|
  | `Technosoftware.UaSolutions.UaClient`        | `Technosoftware.UaClient`        |
  | `Technosoftware.UaSolutions.UaServer`        | `Technosoftware.UaServer`        |
  | `Technosoftware.UaSolutions.UaConfiguration` | `Technosoftware.UaConfiguration` |
  | `Technosoftware.UaSolutions.UaUtilities`     | `Technosoftware.UaUtilities`     |
  | `Technosoftware.UaSolutions.ClientGateway`   | `Technosoftware.ClientGateway`   |

  The package IDs now match the assembly names; namespaces and assembly names are unchanged.
  The four libraries are published to nuget.org and GitHub Packages. The 6.x packages remain
  available on GitHub Packages under their old IDs.
- `UaStandardServer.CreateSessionAsync` now applies the client nonce rules of OPC 10000-4 5.7.2.3.
  On a secured channel a missing or empty nonce is rejected with `BadNonceInvalid`, where a missing
  one used to be accepted. A nonce longer than 128 bytes is rejected on every channel. Clients that
  do not send a nonce on a secured channel must now do so.
- `RequestManager.CancelRequests` takes the session ID of the Cancel request, and Cancel now only
  matches requests of that session. A session could cancel another session's requests before.
- Security: certificate renewal (`ServerConfiguration.UpdateCertificate`) for the default application
  group ignores the issuer certificates supplied in the request, as OPC 10000-12 7.10.5 requires, and
  validates the new certificate against the group's configured trusted and issuer stores. A certificate
  whose CA is not in those stores is rejected with `BadCertificateChainIncomplete`; the issuers a client
  sends are no longer trusted or imported for this group (upstream #4678, ported the way upstream 2.0.1
  does it in #4683). Install the issuing CA in the trust list before pushing a CA-signed certificate.
- An event monitored item that asks for a queue size of 0 or 1 now gets the server default of 1000
  (`EventManager.DefaultEventQueueSize`), as OPC 10000-4 7.21 defines for events. It used to get a
  queue of one.
- History reads: a read-modified request with returnBounds set returns `BadInvalidArgument`, and a
  ReadRawModified request without the times it needs returns `BadHistoryOperationInvalid` instead of
  `BadInvalidTimestampArgument`. `TimestampsToReturn.Neither` is rejected for history reads.

### Changes

- The built-in evaluation license is issued for 7.0. A license for an earlier major version does not
  unlock 7.0.
- Supports .NET 4.8 again, as in 6.1. The UaClient, UaServer, UaConfiguration and UaUtilities packages
  target .NET 10.0, .NET 9.0, .NET 8.0 and .NET 4.8.
- Moved to version 2.0.1 of the OPC Foundation .NET Standard stack, which needs the
  `Microsoft.Extensions.*` and `System.*` packages at 10.0.12.
- X509 user tokens now calculate their signature the way the OPC Foundation stack does:
  - The client uses the security policy of the user token instead of the channel. This also
    changes the signature on a secured channel whose security policy differs from the token's.
  - On a None channel with an enhanced user token policy, client and server sign and verify
    `ServerNonce | Hash(ServerCertificate) | ClientNonce`.
  - The server keeps the client nonce sent on a None channel, which that signature covers. A
    short nonce stays accepted there.

  A session of this kind failed between this version and the OPC Foundation stack before.
- The durable subscription sample in `tutorials/SampleCompany/ReferenceNodeManagers` could not store
  batches and queues on the 2.0 stack and only logged the error. It now writes them with the UA binary
  encoder as `.bin` files, so existing `.txt` files are not read.
- On .NET 4.8 the client could stall for 10 seconds or more during reconnects and subscription
  transfers, long enough to close the session. Each publish response blocked a thread pool thread
  while a reconnect held its lock; it now waits for the lock asynchronously.
- Ported the fixes of the OPC Foundation 1.5.378 maintenance line, which the client and server
  sources are based on:
  - Security: the server always issues random authentication tokens, also on secured channels; user
    identity token decryption errors no longer reveal their cause to the client; the session nonce is
    at least 32 bytes, which fixes connections with Basic128Rsa15; history continuation points have a
    limit, with the new `Session.TrySaveHistoryContinuationPoint`.
  - Server publishing: a publish request could be stranded so that notifications stopped; publish
    queue timestamp ordering; a publish with the maximum TimeoutHint; MaxNotificationsPerPublish 0 now
    means unlimited; queued data is delivered right after a durable subscription transfer; only the
    excess sent messages are evicted when the retransmission queue is full.
  - Server events: the trailing event of a filtered-retain item carries Retain = false; RefreshRequired
    is sent after an event queue overflow lost Condition events; the OpenSecureChannel audit event
    carries the ClientAuditEntryId; triggered items are set for items already queued for publishing.
  - Server browse and read: browse continuation point limits; no continuation point is returned with
    BadNoContinuationPoints or once a browse is finished; ServerTimestamp is the read time for stored
    values; the ServerConfiguration ApplicationUri and ProductUri are filled; aggregate fixes found by
    the CTT.
  - Client: the endpoint list of CreateSession is validated regardless of order; reverse connections
    are held for their own hold time when several servers share one listener.
  - Cancelling a request that has no session yet, such as an ActivateSession, no longer throws.
- The libraries build with warnings as errors again. The OPC Foundation migration analyzer, which the
  move to 2.0 used, is no longer referenced. The calls to `TraceConfiguration.ApplySettings`, which 2.0
  removed, are gone; logging is configured through the `ITelemetryContext`.
- Nullability annotations of the public UaClient API now match what it returns and accepts. The
  signatures are unchanged:
  - `SessionClientExtensions.ReadValuesAsync` and `SessionClientExtensions.CallAsync` return
    `IList<object?>`; an element is `null` when the value or output argument is null.
  - `ReverseConnectManager.OnUpdateConfigurationAsync` accepts a `null` `ReverseConnectClientConfiguration`.
    A configuration without a `ClientConfiguration` now stops the reverse connect service instead of
    throwing a `NullReferenceException`.
  - The `timeProvider` parameter of the `ReverseConnectManager` constructor is `TimeProvider?`.
- When a user token policy names no security policy and the endpoint has none either, the client uses
  `SecurityPolicies.None` for the user token, as the OPC Foundation stack does.
- Compared with 6.2.0, which ports the same 1.5.378 maintenance fixes onto the 1.5.378.182 stack, 7.0
  differs in these points:
  - A certificate renewal whose CA is not in the trust list is rejected with
    `BadCertificateChainIncomplete`; 6.2.0 reports `BadSecurityChecksFailed`.
  - The certificate-push hardening of 6.2.0 (private key resolved once before retries, key copies kept
    alive until the store has exported the certificate) is not part of 7.0, whose certificate update
    uses the 2.0 certificate types.
  - Old overloads are removed rather than marked `[Obsolete]`: `RequestManager.CancelRequests(uint, out
    uint)` and the three-parameter `UaMonitoredItem.CanSendFilteredAlarm` no longer exist.
  - `SetOutputFilePath`, `SetDeleteOnLoad` and `SetTraceMasks` of the application configuration builder
    are not marked `[Obsolete]`, since the 2.0.1 stack does not obsolete `TraceConfiguration`.

### Known Issues

- On .NET 4.8, a dropped connection can freeze the whole process for several seconds, in rare cases for
  up to a minute. When the client's channel loses its connection, the OPC Foundation stack 2.0.1 disposes
  the socket inside the socket's own receive completion. .NET Framework then spins until the socket handle
  is released, and a garbage collection that starts meanwhile cannot complete, so every thread in the
  process waits. Sessions with a short timeout can expire during such a freeze. Running client and server
  in separate processes makes it much rarer, but does not rule it out. .NET 8, 9 and 10 are not affected.
  The fix belongs in the OPC Foundation stack and is tracked upstream in
  [UA-.NETStandard#4981](https://github.com/OPCFoundation/UA-.NETStandard/issues/4981).
  Fixed in 7.0.1, which uses the stack 2.0.2.

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 6.2.3

Security update. The OPC Foundation stack 1.5.378.196 depends on `System.Text.Json` 10.0.8, which has two known
high severity vulnerabilities: [GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg)
(CVE-2026-128145, .NET denial of service) and
[GHSA-mr7c-36pq-2g89](https://github.com/advisories/GHSA-mr7c-36pq-2g89). There is no newer 1.5.378 stack
release, so the packages now depend on the patched version directly.

### Changes

- `Technosoftware.UaSolutions.UaConfiguration` (and so UaClient and UaServer) references `System.Text.Json`
  10.0.16 on .NET 9.0, .NET 8.0 and .NET 4.8. On .NET 10.0 the framework copy is used: install the .NET 10.0.16
  runtime or later, which fixes CVE-2026-128145 there.
- The `Microsoft.Extensions.*` and `System.*` package versions moved to 10.0.16.
- A restore with NuGet audit (`NU1903` as an error) no longer fails.

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 6.2.2

### Breaking Changes

- A server no longer starts with a Client licence. `UaStandardServer` now asks the licence gate for the server
  product when it starts; a Client licence throws `NotSupportedException` there. Server, Client and Server, and
  Client Gateway licences, and the evaluation licence, still start a server.

### Changes

- `LicenseHandler.CheckLicense(licenseData, productVersion, productType)` checks a licence against a product
  version and type without applying it, and returns the reasons when it is not valid. Use it to verify a licence
  before it is handed to a customer. The version rules of 6.x are unchanged: a 6.0 licence unlocks every 6.x
  release, and licences for an earlier major version with a support contract are still accepted.
  
-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 6.2.1

Update to the OPC Foundation Stack Version 1.5.378.196. The server and client fixes of this stack release were
already ported into the UaServer, UaClient and UaConfiguration source in 6.2.0; the stack packages now bring the
matching fixes of the core stack.

### Changes

- Moved to version 1.5.378.196 of the OPC Foundation .NET Standard stack. Its core stack fixes include:
  - The secure channel never answers with an expired token and accepts a just-expired one (upstream #4701).
  - Each incoming request is completed exactly once when the server stops (upstream #4729), and the request
    queue no longer disposes resources its workers still use (upstream #5012).
  - The client channel checks the security policy as the specification requires (upstream #4665).
- The tutorial node manager projects are no longer packed. Both produced `SampleCompany.NodeManagers`, and
  packing them in parallel could fail the release build.
- Tests: the .NET 4.8 test projects reference `Microsoft.AspNetCore.WebUtilities` 2.3.14 (GHSA-6527-9fp8-r4x6),
  and `NodeCacheTestAllMethodsConcurrentlyAsync` only uses nodes that still exist on the server.
  
-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 6.2.0

Update to the OPC Foundation Stack Version 1.5.378.182, together with the server and client fixes of the
1.5.378 maintenance line (master378) ported into the UaServer, UaClient and UaConfiguration source, including
fixes that are not yet in an OPC Foundation release.

### Security

- Certificate renewal (ServerConfiguration.UpdateCertificate) validates the new certificate against the
  server's configured trust and issuer stores and its certificate validation policy. For the application
  certificate group, issuer certificates supplied in the request are ignored: the issuer must already be
  in the server's trust list. Previously a certificate signed by an arbitrary CA was accepted when the
  client passed that CA along (upstream #4678).
- Cancel only affects the requests of the session that sends it; before, a client could cancel requests
  of other sessions with a matching request handle (upstream #4267). Cancelling a request that has no
  session yet, such as an ActivateSession, no longer throws (upstream #3853).
- Session authentication tokens are always random 32-byte values, and identity token decryption failures
  are reported as BadIdentityTokenInvalid without details of the cause (upstream #4665).
- Server nonces have the length the security policy requires, which fixes connections with
  Basic128Rsa15 (upstream #4904).
- The per-session limits for browse and history continuation points are enforced (upstream #4270, #4862).

### Behaviour Changes

- The default AggregateConfiguration has TreatUncertainAsBad = true, as OPC UA Part 13 specifies, and the
  aggregate calculators return the CTT-conformant status codes (upstream #4326).
- HistoryRead rejects TimestampsToReturn.Neither with BadTimestampsToReturnInvalid, a raw-modified read
  without bounds with BadHistoryOperationInvalid, and a read-modified request with ReturnBounds with
  BadInvalidArgument (upstream #4326, #4888).
- Event monitored items created with QueueSize 0 get a queue of EventManager.DefaultEventQueueSize (1000)
  events instead of 1 (upstream #4932).
- MaxNotificationsPerPublish = 0 is treated as unlimited (upstream #4263).
- A subscription that overflowed an event queue holding condition events sends RefreshRequired (upstream #4925).
- When the retransmission queue is full, only the excess sent messages are evicted (upstream #4920).
- A filtered-retain monitored item gets the trailing event of a condition with Retain = false (upstream #4454).
- Queued data is delivered right after a durable subscription transfer (upstream #4622) and after
  ResendData (upstream #4926).
- The client no longer blocks a thread pool thread per outstanding publish while a reconnect or transfer
  is in progress, which could stall clients on .NET 4.8.
- Further fixes for the publish queue (#4017, #4084, #4373), browse continuation points (#4168, #4266,
  #4268), endpoint validation (#4269), ServerTimestamp on reads (#4260), reverse connect (#4341) and
  the ServerConfiguration URIs (#4592).

### API Changes

- `RequestManager.CancelRequests(NodeId sessionId, uint requestHandle, out uint cancelCount)` is new.
  `CancelRequests(uint requestHandle, out uint cancelCount)` is kept, marked `[Obsolete]`, and still
  matches requests of all sessions.
- `UaMonitoredItem.CanSendFilteredAlarm` has an overload with an `out bool overrideRetain` parameter.
- `Session.TrySaveHistoryContinuationPoint` and `EventManager.DefaultEventQueueSize` are new.
- `SetOutputFilePath`, `SetDeleteOnLoad` and `SetTraceMasks` of the application configuration builder are
  `[Obsolete]`, following the obsolete `ApplicationConfiguration.TraceConfiguration` of the stack. Use
  `ITelemetryContext` and `ILogger` based logging instead.

### Integrated OPC UA Stack Version

- Use of the original OPC Foundation Stack Version 1.5.378.182

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 6.1.0

### Enhancements

- Added support for .NET 4.8. The UaClient, UaServer, UaConfiguration and UaUtilities packages now target
  .NET 10.0, .NET 9.0, .NET 8.0 and .NET 4.8. The upcoming version 7 will support .NET 4.8 as well.
- No API changes over 6.0.3 and the same OPC Foundation Stack Version 1.5.378.156.
- On .NET 4.8 the license validation uses BouncyCastle for the signature check, because .NET Framework
  cannot import the license keys. Licenses are the same on all target frameworks.

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 6.0.3

### Changes

- The packages are published to GitHub Packages.
- No functional changes over 6.0.2. This release exists to get a first version on nuget.org but unfortunately
  that was not possible. 6.0.2 remains supported and behaves identically.

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 6.0.2

### Changes

- Improved license validation.
- Fixed a rare crash in the client session: when a publish response returned an error
  while subscriptions were being created or deleted on another thread, the session
  could throw an unhandled exception on a thread pool thread and terminate the process.
- The assembly file version now carries the patch number in the revision field: 6.0.2 ships
  as file version 6.0.0.2. The exact patch level is therefore visible in the file properties,
  which is what we ask for when you report an issue.
- The NuGet packages now show the Technosoftware icon on nuget.org.

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 6.0.1

### Integrated OPC UA Stack Version

- Use of the original OPC Foundation Stack Version 1.5.378.156

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 6.0.0

Version 6.0 has the same functionality as version 5.0.0 and uses also the same OPC Foundation Stack Version 1.5.378.145.

### Breaking Changes:

- Use of the original OPC Foundation Stack Version 1.5.378.145
- Removed Obsolete classes and functions

#### No longer used DLLs:

- Technosoftware.UaTypes.dll
- Technosoftware.UaCore.dll
- Technosoftware.UaBindings.Https.dll

#### Server

- Node Manager public override NodeId Create(ISystemContext context, NodeState node) must be changed to public override NodeId New(ISystemContext context, NodeState node)

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 5.0.2

### Enhancements

#### Client Gateway

- Now supports .NET 10.0, .NET 9.0, .NET 8.0 and .NET 4.8, .NET 4.72 build for x64 applications

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 5.0.1

### Fixes:

#### Server

- Filter certificate validation StatusCodes and Fix 'moreNotifications' handling

#### Client

- Fixed excessive tasks spawning during session connection loss

### Integrated OPC UA Stack Version

The following OPC UA Foundation releases of the OPC UA Stack were integrated:

- 1.5.378.145

Detailed release notes are available [here](https://github.com/OPCFoundation/UA-.NETStandard/releases/tag/1.5.378.145). Some of the changes are listed below.

#### Fixes:

- Fix a bug where a Task.Delay is left over infinitely.
- Fix for crash when processing invalid eventFilter: WhereClause does not contain operand

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 5.0.0

### New features:

#### Client Gateway

- Added Technosoftware.ClientGateway package allowing UA clients to access data from OPC DA/AE/HDA servers.

#### Server

- Support for async method calls by implementing IAsyncNodeManager interface
- New Task based Request Queue
- New generated Code with async Method Call handlers & async Service Calls
- New extended CustomNodeManager with support for SamplingGroup Mechanism

### Changes:

- Enhanced license handling for support contracts

### Breaking Changes:

#### Server

- UaServer: All classes are now under one namespace (Technosoftware.UaServer)
- IUaMonitoredItem Interface extended & used instead of UaMonitoredItem Class
- New IUaSession Interface instead of Session Class
- IUaSesssionManager, IUaSubscriptionManager, IUaSubscription & IuaServerData interfaces extended
- Renamed UaImpersonateUserEventArgs to ImpersonateUserEventArgs
- Renamed several event handlers to correct naming issues, e.g. SessionCreatedEvent -> SessionCreated
- Merged UaStandardServer into UaServer, simplifying class usages. UaGenericServer and UaGenericNodeManager no longer exists

#### Client

- All sync methods are now marked as deprecated
- NodeCache now has an async interface (to have access to the ITypeTable interface use the .TypeTree property or AsNodeTable method 
- ApplicationInstance Methods Returning a task have Async suffixes

### Fixes:

#### Server

- Fix Subscription Keepalive being sent on first publish
- Handle unsent requests on closed SecureChannel to be sent on new channel of the same session

#### Client

- Disable Subscription cleanup if subscriptions are being created
- Fix subscription leaking due to not completed PublishResponseMessageWorkerAsync tasks
- Fix subscription leaking due to not completed PublishResponseMessageWorkerAsync tasks

### Integrated OPC UA Stack Versions

The following OPC UA Foundation releases of the OPC UA Stack were integrated:

- 1.5.378.134
- 1.5.378.106
- 1.5.378.10-preview
- 1.5.377.21

Detailed release notes are available [here](https://github.com/OPCFoundation/UA-.NETStandard/releases). Some of the changes are listed below.

#### Breaking Changes:

- ICertificateStore Async Methods now have async suffixes, old names deprecated
- All obsolete Methods removed

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 4.3.0

### Fixes
- Reworked license handling. IsLicensed showed false even a valid license was used

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 4.2.0

### Breaking Changes:
- Merged UaStandardServer into UaServer, simplifying class usages. UaGenericServer and UaGenericNodeManager no longer exists
- Renamed IUaNodeManager to IUaStandardNodeManager and IUaBaseNodeManager to IUaNodeManager

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 4.1.1

### Security Fix
- Fixed Microsoft Security Advisory [CVE-2025-55315](https://github.com/advisories/GHSA-5rrx-jjjq-q2r5) | NET Security Feature Bypass Vulnerability (Bump Microsoft.AspNetCore.Server.Kestrel.Core from 2.3.0 to 2.3.6)

### Changes:

- Updated dependencies

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 4.1.0

### Changes:

- Enhanced license handling for support contracts

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 4.0.4

### Changes:

- Enhanced license handling for upcoming product releases
- Updated dependencies

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 4.0.3

### Changes:

- Documentation related changes

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 4.0.2

This release is based on the 1.05.05 Nodeset with generated files from the ModelCompiler.
It contains important bug fixes which were found after the last OPC UA Core Stack 1.05.376 release,
as well as new features.

### Integrated OPC UA Stack Versions

The following OPC UA Foundation releases of the OPC UA Stack were integrated:

- 1.5.376.244
- 1.5.376.235
- 1.5.376.213
- 1.5.375.457
- 1.5.374.176
- 1.5.375.443
- 1.5.374.168
- 1.5.374.158
- 1.5.374.126
- 1.5.374.124
- 1.5.374.118

Detailed release notes are available [here](https://github.com/OPCFoundation/UA-.NETStandard/releases). Some of the changes are listed below.

### Enhancements

- Enhance enum definition handling and validation.
- Enhance role permission validation on server.

### New Features

- Implement Support for PEM Public Keys in Directory Certificate Store.
- Allow to modify sensitivity of KeepAliveStopped on Client.
- Add support for Async Service Calls in the generated files.
- Allow setting a temporary Context for using IEncoders in custom code
- Add Support for Durable Subscriptions by implementing needed persistence code in custom Interfaces.

### Breaking Changes:

- Updated XML-Encoding / XML-Decoding of Matrix Element in Variant to conform to Specification
- Interface extensions in the Server to support Durable Subscriptions
- A valid CertificateStore Configuration is now enforced on Startup

### Fixes

- Fix Client removing subscription if publish response is received before createSubscriptionResponse.
- Fix Subscription Diagnostics DataChangeNotificationsCount being calcualted incorrectly.
- Fix XML Encoding and decoding of Matrix element to conform to specification.
- Fix closing of shared Transport Channel in Recreate Scenario on client.
- Fix Regression - Sampling Group disposing m_shutdownEvent in Shutdown Method on server.
- Fix ValueRank for Base Variable State
- UserIdentityToken now uses UTF-8 Encoded byte Array for storing unencrypted password.
- Fix: SecurityToken renewal
- Remove oldest channel if not used by session
- Fix reconnect when ReverseConnection is used
- Add support for SupportsFilteredRetain
- Fix RegisterWithDiscoveryServer method not using a certificate for the secure channel

### NET target added

- The NET 9.0 target has been added.

### NET target removed

- The NET 7.0 outdated target has been removed.
- The NET 6.0 outdated target has been removed.

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 4.0.1

### Enhancements
- Update to 1.05.04 nodeset

### Fixes
- Fixed handling of fields if they are not in the exact same order (CompareDistinguishedNameFields)

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 4.0.0

### New Features
- Support of .NET 9.0

### Enhancements
- Security Enhancements

### Breaking Changes
- Removed support of .NET 7.0. End of Support was 14-MAY-2024.
- Splitted UaCore and added Technosoftware.UaCore.Security.Certificates and Technosoftware.UaUtilities

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.4.1

### Changes:

- Documentation related changes

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.4.0

This release is based on the 1.05.05 Nodeset with generated files from the ModelCompiler.
It contains important bug fixes which were found after the last OPC UA Core Stack 1.05.376 release,
as well as new features.

### Integrated OPC UA Stack Versions

The following OPC UA Foundation releases of the OPC UA Stack were integrated:

- 1.5.376.244
- 1.5.376.235
- 1.5.376.213
- 1.5.375.457
- 1.5.374.176
- 1.5.375.443
- 1.5.374.168
- 1.5.374.158
- 1.5.374.126
- 1.5.374.124
- 1.5.374.118

Detailed release notes are available [here](https://github.com/OPCFoundation/UA-.NETStandard/releases). Some of the changes are listed below.

### Enhancements

- Enhance enum definition handling and validation.
- Enhance role permission validation on server.

### New Features

- Implement Support for PEM Public Keys in Directory Certificate Store.
- Allow to modify sensitivity of KeepAliveStopped on Client.
- Add support for Async Service Calls in the generated files.
- Allow setting a temporary Context for using IEncoders in custom code
- Add Support for Durable Subscriptions by implementing needed persistence code in custom Interfaces.

### Breaking Changes:

- Updated XML-Encoding / XML-Decoding of Matrix Element in Variant to conform to Specification
- Interface extensions in the Server to support Durable Subscriptions
- A valid CertificateStore Configuration is now enforced on Startup

### Fixes

- Fix Client removing subscription if publish response is received before createSubscriptionResponse.
- Fix Subscription Diagnostics DataChangeNotificationsCount being calcualted incorrectly.
- Fix XML Encoding and decoding of Matrix element to conform to specification.
- Fix closing of shared Transport Channel in Recreate Scenario on client.
- Fix Regression - Sampling Group disposing m_shutdownEvent in Shutdown Method on server.
- Fix ValueRank for Base Variable State
- UserIdentityToken now uses UTF-8 Encoded byte Array for storing unencrypted password.
- Fix: SecurityToken renewal
- Remove oldest channel if not used by session
- Fix reconnect when ReverseConnection is used
- Add support for SupportsFilteredRetain
- Fix RegisterWithDiscoveryServer method not using a certificate for the secure channel

### NET target added

- The NET 9.0 target has been added.

### NET target removed

- The NET 7.0 outdated target has been removed.
- The NET 6.0 outdated target has been removed.

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.3.2

### Enhancements
- Improved error messages and error handling


### Known Issues
- Synchronous Reconnect unstable

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.3.1

### Security Fix
- Fixed Microsoft Security Advisory [CVE-2024-38095]( https://github.com/advisories/GHSA-447r-wph3-92pm) | .NET Denial of Service Vulnerability (Bump System.Formats.Asn1 from 8.0.0 to 8.0.1)

### Changes
- Bump BouncyCastle.Cryptography from 2.3.1 to 2.4.0
- Bump MQTTnet from 4.3.3.952 to 4.3.6.1152

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.3.0

### Enhancements
- Added Role based User management
- NuGet packages are now available as Github nuget registry

### Changes
- Updated to OPC UA 1.05.03
- Bump BouncyCastle.Cryptography from 2.3.0 to 2.3.1
- Improve client for sessions and subscriptions
- Moved reference applications to the **reference** directoy
- New tutorial examples can be found now in the **tutorials** directory
- Added GetApplicationInstanceCertificateExpiryDateAsync()
- The Technosoftware.UaCore nuget package now includes support again for .NET 4.7.2 and .NET 4.6.2 to be 
  able to create custom builds of the solutions
- Validates the ServerCertificate ApplicationUri to match the ApplicationUri of the Endpoint for an open call (Spec Part 4 5.4.1)
- Implement OpenSecureChannel in compliance with Spec Part 5.4.1
- check Application URI of the server Certificate on OpenSecureChannel
- The ApplicationUri specified in the Server Certificate must match the ApplicationUri provided in the EndpointDescription.

### Fixed issues
- Use EphemeralKeySet for certificates with private key on supporting platforms

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.2.3

### Changes
- NuGet packages are now only distributed locally in the repositories
- Added support of .NET 8.0
- Make CertStoreIdentifier.GetCertificateStoreTypeByName and RegisteredStoreTypeNames public

### Fixed issues
- Fix for references that may cause a memory leak
- GDS: add ArgumentException to Method CreateCACertificateAsync
- Array xmlns encoding/decoding always uses UA namespace
- Implement the close async codepath
- Implement the reconnect and republish with async service calls

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.2.2

### Changes
- Includes all changes and fixes from the [OPC UA 1.04 Maintenance Update 1.4.372.76](https://github.com/OPCFoundation/UA-.NETStandard/releases/tag/1.4.372.76).
- Integrated PubSub

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.1.9

### Fixed issues
- Fix for 'BadTooManyOperations' in session.publish / 'BadServerHalted' when server is stopped.
- Fixed status code when server is shutdown
- Add latest statuscodes from 1.05.03 to support new BadServerTooBusy error code
- Added default throttle delay in case an unknown error is returned on a publish request service call
- Removed extra unnecessary code and fixed use of userWriteMask
- Removed extra unnecessary code in  CompareArray<T>
- Fixed userWriteMask

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.1.8

### Changes
- Fixed Microsoft Security Advisory [CVE-2023-38180](https://github.com/OPCFoundation/UA-.NETStandard/releases/tag/1.4.371.91): .NET Denial of Service Vulnerability
- Support for session reconnect from distributed clients
- Truncate inner diagnostics if nested depth too high
- Better NodeId/ExpandedNodeId built in types handling
- Zip embedded Opc.Ua.NodeSet2.xml to reduce assembly size
- Improve ArraySegmentStream hotpath
- Always use ArrayPool.Shared for optimized use of buffers in buffer manager
- Fix corner cases of subscription transfer
- '#' is not treated as a reserved character in RelativePath's text format
- Fixed NodeId.CompareTo() null reference exception
- Refactor IEncoder/IDecoder to derive from IDisposable
- Support client activities on all target platforms

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.1.5

### Changes
- Support use of opc.https endpoint url for client and server.
- Support custom cert store with flat directory structure

### Fixed issues
- Fixed issues with use of opc.https introduced in 3.1.4.

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.1.4

### Changes
- Support use of opc.https endpoint url for client and server.

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.1.3

### Changes
- Removed unused System.Security.Cryptography.Pkcs

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.1.1

### Changes
- Includes all changes and fixes from the [OPC UA 1.04 Maintenance Update 1.4.371.91](https://github.com/OPCFoundation/UA-.NETStandard/releases/tag/1.4.371.91).

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.1.0

### Breaking Changes
- Removed support of .NET 4.6.2 and .NET 4.7.2
- SendCertificateChain default is now true

### Fixed issues
- Fixed issue in macOS, when cert chains are used the X509Certificate2 constructor throws exception
- Do not dispose the stream if the BinaryEncoder leaveopen flag is set in the constructor + ported tests from JSON
- Improve hashcode calculation for some built in types
- Fixes to support structures with allowsubtypes
- Close socket if a client stops processing responses.

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.0.5

### Changes
- Updated some dependencies

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.0.4

### Changes
- Includes all changes and fixes from the [OPC UA 1.04 Maintenance Update 1.4.371.60](https://github.com/OPCFoundation/UA-.NETStandard/releases/tag/1.4.371.60).

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.0.3

### Changes
- Added support of PubSub

-------------------------------------------------------------------------------------------------------------
## OPC UA Solutions .NET - 3.0.2

### Breaking Changes
- License
  - A new license ist needed. Old licenses from 2.3 or earlier will no longer work with 3.0 and above.
  - Product puchases from 2021 and 2022 can get a new license free of charge. Either through their online account or by sending us an Email.
  - All others can order an OPC UA Support subscription incl. Update [here](https://technosoftware.com/product/opc-support-subscription-update/). Be aware that you need the original invoice as proof of your license.
- removed support of .NET Core 3.1 because of end of life (see [here](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core))

### Changes
- Includes all changes and fixes from the [OPC UA 1.04 Maintenance Update 1.4.371.50](https://github.com/OPCFoundation/UA-.NETStandard/releases/tag/1.4.371.50).
