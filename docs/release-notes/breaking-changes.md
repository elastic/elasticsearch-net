---
navigation_title: "Breaking changes"
mapped_pages:
  - https://www.elastic.co/guide/en/elasticsearch/client/net-api/current/breaking-changes-policy.html
---

# Elasticsearch .NET Client breaking changes [elasticsearch-net-client-breaking-changes]

Breaking changes can impact your Elastic applications, potentially disrupting normal operations. Before you upgrade, carefully review the Elasticsearch .NET Client breaking changes and take the necessary steps to mitigate any issues. To learn how to upgrade, check [Upgrade](docs-content://deploy-manage/upgrade.md).

% ## Next version [elasticsearch-net-client-nextversion-breaking-changes]

% ::::{dropdown} Title of breaking change
%
% **Impact**: High/Low.
%
% Description of the breaking change.
% For more information, check [PR #](PR link).
%
% ::::

## Next version [elasticsearch-net-client-nextversion-breaking-changes]

### Overview

- [1. `WaitForActiveShards` is a URL parameter](#1-wait-for-active-shards)
- [2. Removed `Q(string, IStringable)` overload of request types](#2-query-string-overload)
- [3. `ChoiceDecisionQuestionDescriptor.Choices` takes a builder of nullable strings](#3-choices-builder)
- [4. Removed `RetentionPolicy()` and `ChunkingSettings()` setters](#4-removed-parameterless-setters)
- [5. Tokenizers, token filters and char filters are a name or a definition](#5-analysis-component-unions)
- [6. A `null` converted into a named union leaves the field out](#6-named-union-null)
- [7. `IndexSettings.AutoExpandReplicas` is a `ValueOrNull<string>?`](#7-auto-expand-replicas)
- [8. `GrantApiKey.RoleDescriptors` is one map of role descriptors](#8-grant-api-key-role-descriptors)
- [9. The search failures of the by-query responses are `PaginatedSearchFailure`](#9-paginated-search-failure)
- [10. The lifecycle retention properties are strings](#10-lifecycle-retention-strings)
- [11. Removed `MustExist` from the add and remove index alias actions](#11-alias-must-exist)
- [12. The data recovery APIs name a recovery point a backup](#12-data-recovery-backups)

### Breaking changes

#### 1. `WaitForActiveShards` is a URL parameter [1-wait-for-active-shards]

**Impact**: Low.

`WaitForActiveShards` implements `IUrlParameter` and no longer implements `IStringable`. The change corrects two defects of the request properties of this type, for example `DeleteRequest.WaitForActiveShards`: reading the property after setting it threw an `InvalidCastException`, and setting it to `null` threw a `NullReferenceException`. The property now returns the value that was set, and setting it to `null` removes the query parameter.

The parameterless `GetString()` is removed. Use `Value`, which holds the same text. For a `default` value, `GetString()` returned an empty string and `Value` is `null`. Code that passes a `WaitForActiveShards` where an `IStringable` is expected no longer compiles.

`WaitForActiveShards.All` is `readonly`, so code that assigns it no longer compiles. Keep the value you need in a field or variable of your own.

#### 2. Removed `Q(string, IStringable)` overload of request types [2-query-string-overload]

**Impact**: Low.

The protected method `Q(string, IStringable)` of the request base class `Request<TParameters>` is removed. A class that derives from a request type and calls it binds to `Q(string, object?)` after a recompile. A `WaitForActiveShards` argument needs no change, because the transport formats it through `IUrlParameter` and the query value stays the same. For an argument of a type of your own that implements `IStringable`, the transport formats the value without a call to `IStringable.GetString()`, so pass `value.GetString()` to keep the query value. A derived class compiled against an earlier version of the client fails with a `MissingMethodException` until it is recompiled.

#### 3. `ChoiceDecisionQuestionDescriptor.Choices` takes a builder of nullable strings [3-choices-builder]

**Impact**: Low.

The setter `ChoiceDecisionQuestionDescriptor.Choices(Action<...>)` takes a `FluentDictionaryOfStringNullableString`,
which builds the `IDictionary<string, string?>` of `ChoiceDecisionQuestion.Choices`. Code that names
`FluentDictionaryOfStringString` there no longer compiles, and code compiled against an earlier version of the client
fails with a `MissingMethodException` at that call until it is recompiled. A call with a lambda compiles without a
change.

#### 4. Removed `RetentionPolicy()` and `ChunkingSettings()` setters [4-removed-parameterless-setters]

**Impact**: Low.

`UpdateTransformRequestDescriptor` and `UpdateTransformRequestDescriptor<TDocument>` lose the setter with no parameter
`RetentionPolicy()`, and `SemanticTextPropertyDescriptor` and `SemanticTextPropertyDescriptor<TDocument>` lose
`ChunkingSettings()`. Each call of `RetentionPolicy()` threw a `NullReferenceException`. `ChunkingSettings()` built
chunking settings with the required members `MaxChunkSize` and `Strategy` unset, a mapping that Elasticsearch rejects
with status 400.

The action parameter of `RetentionPolicy(Action<...>)` and of `ChunkingSettings(Action<...>)` no longer accepts `null`.
In a project with nullable annotations a nullable action gets the warning CS8604, and a `null` action throws a
`NullReferenceException`. Pass an action that sets the members of the retention policy or of the chunking settings. Code
compiled against an earlier version of the client fails with a `MissingMethodException` at a call of a removed setter
until it is recompiled.

#### 5. Tokenizers, token filters and char filters are a name or a definition [5-analysis-component-unions]

**Impact**: High.

The analyze request, the categorization analyzer of a machine learning job and the custom analyzer of the
`categorize_text` aggregation take each tokenizer, token filter and char filter by name or by definition, as
Elasticsearch accepts them. The classes `Tokenizer`, `TokenFilter` and `CharFilter` of the namespace
`Elastic.Clients.Elasticsearch.Analysis` hold a name or a definition. A JSON string reads as a name and a JSON object as
a definition. A job whose categorization analyzer names its tokenizer, such as the analyzer that Elasticsearch gives a
job with a categorization field and no analyzer of its own (`"tokenizer": "ml_standard"`), made the read of the job
throw a `JsonException`. The client now reads the names.

The definitions keep the names of the Elasticsearch specification, so the types and members of the three families carry
`Definition` after the family name:

- `ITokenizer`, `ITokenFilter` and `ICharFilter` become `ITokenizerDefinition`, `ITokenFilterDefinition` and
  `ICharFilterDefinition`.
- The dictionary types `Tokenizers`, `TokenFilters` and `CharFilters` become `TokenizerDefinitions`,
  `TokenFilterDefinitions` and `CharFilterDefinitions`, and their descriptors `TokenizersDescriptor`,
  `TokenFiltersDescriptor` and `CharFiltersDescriptor` become `TokenizerDefinitionsDescriptor`,
  `TokenFilterDefinitionsDescriptor` and `CharFilterDefinitionsDescriptor`.
- The plugin carriers `UnknownTokenizer`, `UnknownTokenFilter` and `UnknownCharFilter` become
  `UnknownTokenizerDefinition`, `UnknownTokenFilterDefinition` and `UnknownCharFilterDefinition`.
- The lookups `TryGetTokenizer(string, out ITokenizer)` and `TryGetTokenizer<T>` of the dictionaries become
  `TryGetTokenizerDefinition(string, out ITokenizerDefinition)` and `TryGetTokenizerDefinition<T>`, and the same holds
  for `TryGetTokenFilter` and `TryGetCharFilter`.
- The public converters of the namespace `Elastic.Clients.Elasticsearch.Analysis.Json` follow their types:
  `ITokenizerConverter`, `TokenizersConverter` and `UnknownTokenizerConverter` become `ITokenizerDefinitionConverter`,
  `TokenizerDefinitionsConverter` and `UnknownTokenizerDefinitionConverter`, and the same holds for the token filters
  and the char filters.

A variant method carries the full name of its variant class, such as `StandardTokenizer(...)` in place of
`Standard(...)` and `LowercaseTokenFilter(...)` in place of `Lowercase(...)`. In the index settings,
`.Tokenizers(t => t.Standard("t1"))` becomes `.Tokenizers(t => t.StandardTokenizer("t1"))`. The factories
`TokenizerFactory`, `TokenFilterFactory` and `CharFilterFactory` build a name with `Name(...)` or a definition with
`Definition(...)`, and the variant methods move to `TokenizerDefinitionFactory`, `TokenFilterDefinitionFactory` and
`CharFilterDefinitionFactory`: `.Tokenizer(t => t.Standard())` becomes
`.Tokenizer(t => t.Definition(d => d.StandardTokenizer()))`, and `.Filter(f => f.Lowercase())` becomes
`.Filter(f => f.Definition(d => d.LowercaseTokenFilter()))`.

The properties change their types:

| Type | Property | Earlier type | New type |
|---|---|---|---|
| `AnalyzeIndexRequest`, `CategorizationAnalyzerDefinition` | `Tokenizer` | `ITokenizer?` | `Tokenizer?` |
| `AnalyzeIndexRequest`, `CategorizationAnalyzerDefinition` | `Filter` | `ICollection<ITokenFilter>?` | `ICollection<TokenFilter>?` |
| `AnalyzeIndexRequest`, `CategorizationAnalyzerDefinition` | `CharFilter` | `ICollection<ICharFilter>?` | `ICollection<CharFilter>?` |
| `CustomCategorizeTextAnalyzer` | `Tokenizer` | `string?` | `Tokenizer?` |
| `CustomCategorizeTextAnalyzer` | `Filter` | `ICollection<string>?` | `ICollection<TokenFilter>?` |
| `CustomCategorizeTextAnalyzer` | `CharFilter` | `ICollection<string>?` | `ICollection<CharFilter>?` |
| `IndexSettingsAnalysis` | `Tokenizers` | `Tokenizers?` | `TokenizerDefinitions?` |
| `IndexSettingsAnalysis` | `TokenFilters` | `TokenFilters?` | `TokenFilterDefinitions?` |
| `IndexSettingsAnalysis` | `CharFilters` | `CharFilters?` | `CharFilterDefinitions?` |

The descriptors of the first three types take `Tokenizer?` or `Func<TokenizerFactory, Tokenizer>` for the tokenizer,
and a collection, `params TokenFilter[]` or `params Func<TokenFilterFactory, TokenFilter>[]` for the token filters, and
the same for the char filters. The descriptor of `IndexSettingsAnalysis` keeps its method names and takes the renamed
dictionary types and descriptors.

A string, a variant class and a collection expression of both assign to these properties without a change, as in
`Tokenizer = "standard"`, `Tokenizer = new StandardTokenizer()` or `Filter = ["lowercase", new StopTokenFilter()]`.
These forms need a change:

- A read of a property as an interface or a string, as in `ITokenizer t = request.Tokenizer`. A `Tokenizer` holds a
  name in `Value1` or a definition in `Value2`, and its `Tag` is `UnionTag.T1` for a name and `UnionTag.T2` for a
  definition.
- An assignment of a `List<ITokenFilter>` or a `string[]` variable. Convert each item, as in
  `names.Select(x => new TokenFilter(x)).ToList()`.
- An assignment of a value that has no implicit conversion: a value whose static type is a definition interface, a
  plugin carrier such as `UnknownTokenFilterDefinition`, and a class of your own that you register for a plugin
  variant. Pass such a value to the constructor, as in `Filter = [new TokenFilter(value)]`.
- The registration of a plugin variant: `settings.Variants.Register<ITokenFilter, T>(...)` becomes
  `Register<ITokenFilterDefinition, T>(...)`, and the class `T` implements `ITokenFilterDefinition`.

Some calls on the collections of these properties compile and behave differently. `Contains`, `Remove` and `IndexOf`
with a string or a variant class find no entry, because the argument converts to a new `TokenFilter` or `CharFilter`,
which compares by reference. `analyzer.Filter.Remove("lowercase")` returns `false` and leaves the entry. Find the entry
through `Tag` and `Value1` for a name or `Value2` for a definition, then pass the entry you found:

```csharp
var lowercase = analyzer.Filter.First(x => x.Tag == UnionTag.T1 && x.Value1 == "lowercase");
analyzer.Filter.Remove(lowercase);
```

`OfType<StopTokenFilter>()` and the like on these collections find nothing, because each entry is a `TokenFilter`.
`analyzer.Filter.Select(x => x.Value2).OfType<StopTokenFilter>()` finds the definitions.

A compiler before C# 13 does not order overloads by priority. With such a compiler, the calls `Filter()`,
`CharFilter()` and `Tokenizer(null)` of `CustomCategorizeTextAnalyzerDescriptor` report CS0121, because each property
has a setter for a value and a setter for a factory. `Filter(Array.Empty<TokenFilter>())`,
`CharFilter(Array.Empty<CharFilter>())` and `Tokenizer((Tokenizer?)null)` compile.

Code compiled against an earlier version of the client that uses a renamed type or member, or a property or setter of
these types, fails with a `TypeLoadException` or a `MissingMethodException` until it is recompiled.

#### 6. A `null` converted into a named union leaves the field out [6-named-union-null]

**Impact**: Low.

A property typed as a named union, such as `ByteSize`, `Fuzziness`, `GeoLocation`, `MinimumShouldMatch` or
`BucketsPath`, takes a value of one of its types through an implicit conversion. A `null` of such a type, such as a
`string` variable that is `null`, now converts to `null`, so the property stays unset and the request leaves the field
out. Earlier versions of the client sent the JSON `null`. An index settings update resets a setting whose value is the
JSON `null` to its default, so code that reset a setting this way, such as `Translog.FlushThresholdSize = size` with a
`null` `size`, now leaves the setting as it is. Construct the union to send the `null`:
`FlushThresholdSize = new ByteSize((string)null!)`. In a project with nullable annotations the conversions take a
nullable value: assigning a `string?` to a nullable property no longer gets the warning CS8604, and assigning the
result to a variable that is not nullable gets CS8600.

#### 7. `IndexSettings.AutoExpandReplicas` is a `ValueOrNull<string>?` [7-auto-expand-replicas]

**Impact**: Low.

The property `IndexSettings.AutoExpandReplicas` is a `ValueOrNull<string>?`, which tells the JSON `null`
(`ValueOrNull.Null`) apart from an unset property. A settings update that sends `ValueOrNull.Null` resets the setting to
its default. A JSON `null` for the field reads as `ValueOrNull.Null`, where it read as an unset property. An assignment
of a `string`, of a `string?` variable and of `null` compiles without a change and means what it meant. So do a read
into a `string?`, `==` and `!=` with a `string`, a test for `null` and a string interpolation.

These uses change:

- A member access through the property fails with CS1061, as in `settings.AutoExpandReplicas?.Length`. Convert to
  `string?` first, or read `.Value`.
- A pattern on the property fails: `is string s` with CS8121 and `is "0-1"` with CS9135.
- A conditional expression between the property and a `string` fails with CS0172 where it has no target type.
- `Equals` with a `string` compiles and gives `false`, where it gave `true`. Compare with `==`.
- A boxed value is the wrapper, so after `object o = settings.AutoExpandReplicas`, `o is string` is `false`.
- The operator `??` with a `string` on its right side gives a `ValueOrNull<string>`, so a `var` declaration takes the
  type of the wrapper.

`IndexSettingsDescriptor` and `IndexSettingsDescriptor<TDocument>` keep `AutoExpandReplicas(string?)` and gain
`AutoExpandReplicas(ValueOrNull<string>?)`. With `LangVersion` 12 or lower, `.AutoExpandReplicas(null)` and
`.AutoExpandReplicas(default)` fail with CS0121, because the compiler ignores the overload priority of the new setter. A
`string` variable that is `null` compiles. Code compiled against an earlier version of the client fails with a
`MissingMethodException` at a read or a write of the property until it is recompiled.

#### 8. `GrantApiKey.RoleDescriptors` is one map of role descriptors [8-grant-api-key-role-descriptors]

**Impact**: Low.

`GrantApiKey.RoleDescriptors` is an `IDictionary<string, RoleDescriptor>?`, where it was a list of such maps.
Elasticsearch accepts one object keyed by the role name and rejects an array with status 400, so a request that set the
list failed before. Code that assigns a list of maps no longer compiles. In `GrantApiKeyDescriptor` and
`GrantApiKeyDescriptor<TDocument>`, the setter `RoleDescriptors(...)` takes one map or one action that builds it, and
the `params` setters of maps and of actions are gone. `AddRoleDescriptor(...)` adds one entry. Code compiled against an
earlier version of the client fails with a `MissingMethodException` at a read or a write of the property until it is
recompiled.

#### 9. The search failures of the by-query responses are `PaginatedSearchFailure` [9-paginated-search-failure]

**Impact**: Low.

`Failures` of `DeleteByQueryResponse`, `ReindexResponse`, `UpdateByQueryResponse` and `ReindexTaskResult` is an
`IReadOnlyCollection<Union<BulkIndexByScrollFailure, PaginatedSearchFailure>>?`, where its second arm was
`ShardFailure`. Elasticsearch writes the `status` of these search failures as a number, which `ShardFailure.Status`, a
`string?`, could not read, so the client threw on each such response that held a search failure.
`PaginatedSearchFailure` has the required members `Reason` and `Status`, an `int`, and the optional members `Index`,
`Node` and `Shard`. It has no `Primary`.

Code that reads the second arm as a `ShardFailure` no longer compiles. Code compiled against an earlier version of the
client fails with a `MissingMethodException` at a read of `Failures` until it is recompiled.

#### 10. The lifecycle retention properties are strings [10-lifecycle-retention-strings]

**Impact**: Low.

The retention properties of the data stream lifecycle and of the failure store lifecycle are a `string?`, where they
were a `Duration?`: `DataRetention`, `EffectiveRetention` and `FrozenAfter` of `DataStreamLifecycle` and
`DataStreamLifecycleWithRollover`, `DataRetention` of `FailureStoreLifecycle`, `FailureStoreLifecycleTemplate` and
`PutDataLifecycleRequest`, and `DefaultRetention` and `MaxRetention` of `GlobalRetention`. Elasticsearch reads and
writes each of these fields as a duration text such as `7d` and rejects a number. The setters of the descriptors take a
`string?` too.

An assignment of a text such as `"7d"` compiles without a change. An assignment of a `TimeSpan`, of a number of
milliseconds or of a `Duration` no longer compiles, and neither does a read into a `Duration`. Pass a duration text, and
assign a text that you read to a `Duration` to get its `TimeSpan` with `ToTimeSpan()`. Code compiled against an earlier
version of the client fails with a `MissingMethodException` at a read or a write of these properties until it is
recompiled.

#### 11. Removed `MustExist` from the add and remove index alias actions [11-alias-must-exist]

**Impact**: Low.

`AddAction` and `RemoveIndexAction` of the alias update request lose the property `MustExist`, and
`AddActionDescriptor`, `AddActionDescriptor<TDocument>` and `RemoveIndexActionDescriptor` lose the setter
`MustExist(bool?)`. Elasticsearch rejects `must_exist` on these actions with the error `[must_exist] is unsupported for
[...]`, so a request that set it failed. `RemoveAction` keeps `MustExist`. Remove the assignment or the call. Code
compiled against an earlier version of the client fails with a `MissingMethodException` at a read or a write of the
property until it is recompiled.

#### 12. The data recovery APIs name a recovery point a backup [12-data-recovery-backups]

**Impact**: Low.

The data recovery APIs of Elasticsearch Serverless identify the state to recover from as a backup:

- `GetRecoveryPoints` and `GetRecoveryPointsAsync` of the data recovery namespace become `GetBackups` and
  `GetBackupsAsync` on the path `_data_recovery/backups`, with the types `GetBackupsRequest`,
  `GetBackupsRequestDescriptor`, `GetBackupsRequestParameters` and `GetBackupsResponse`. The response lists `Backups`,
  where it listed `RecoveryPoints`.
- `GetRecoverySources` takes the id of a backup, on the path `_data_recovery/backups/{backup_id}/sources`. Its query
  parameter `Expression` becomes `SourcePatterns`, and `RecoveryPointEndTime` is gone.
- `GetRecoverySourcesResponse` and `StartRecoveryResponse` hold a `Backup`, where they held a `RecoveryPoint`.
- The type `Point` becomes `Backup` and gains the required member `Id`.
- `Recovery` and `GetRecoveryResponse` hold a `BackupId`, where they held a `RecoveryPoint`.
- `StartRecoveryRequest` takes a `BackupId` in place of `RecoveryPointEndTime`.

Code compiled against an earlier version of the client fails with a `TypeLoadException` or a `MissingMethodException`
at a use of a renamed type or member until it is recompiled.

## 9.6.0 [elasticsearch-net-client-960-breaking-changes]

### Overview

- [1. Connection limit no longer defaults to 80](#1-connection-limit)
- [2. Cancelled requests are `PipelineFailure.Cancelled`](#2-cancelled-requests)
- [3. Client settings are locked once a client uses them](#3-locked-settings)
- [4. Retry and timeout settings are enforced](#4-retry-settings)
- [5. Stream responses throw on an unexpected `Content-Type`](#5-stream-content-type)
- [6. Removed and internal transport types](#6-removed-types)
- [7. New member on `IBulkAllRequest<T>`](#7-bulkall-request-member)

### Breaking changes

Changes 1 to 6 come with `Elastic.Transport` 2.0.0. See the transport's [migration guide](https://github.com/elastic/elastic-transport-net/blob/main/docs/migration-2.0.md) for the full list.

#### 1. Connection limit no longer defaults to 80 [1-connection-limit]

**Impact**: Medium.

`ConnectionLimit` defaults to no limit instead of 80, so a client opens as many connections to a node as it has requests in flight. If you relied on the cap to protect a server, set `ConnectionLimit(80)` on the client settings.

#### 2. Cancelled requests are `PipelineFailure.Cancelled` [2-cancelled-requests]

**Impact**: Low.

A request cancelled through its `CancellationToken` used to be reported as `PipelineFailure.BadRequest`. `TransportException.FailureReason` is now `Cancelled` and `ApiCallDetails.IsCancelled` is `true`. Code that switches over every `PipelineFailure` needs a `Cancelled` case, and code that treated a cancel as `BadRequest` should check `IsCancelled` first.

#### 3. Client settings are locked once a client uses them [3-locked-settings]

**Impact**: Medium.

Changing an `ElasticsearchClientSettings` after creating a client from it throws an `InvalidOperationException`. Finish configuring first, or copy the settings and change the copy.

#### 4. Retry and timeout settings are enforced [4-retry-settings]

**Impact**: Medium.

`MaxRetries` now bounds the attempts of a request (it used to try every node), `MaxRetryTimeout` bounds the whole request including retries (it was ignored), and `UserAgent`, `ForceNode`, `DisableSniff`, `EnableHttpCompression`, `MaxRetries` and `DisablePings` set on a single request override the client settings. Set these to the values you mean.

#### 5. Stream responses throw on an unexpected `Content-Type` [5-stream-content-type]

**Impact**: Low.

`ElasticsearchStreamResponse` (for example ES|QL and `search_mvt`) used to return an empty body with status `200` when
the server answered with another `Content-Type` than the request's `Accept`. The call now throws an
`UnexpectedTransportException`, and its message names both content types. The `InnerException` is a `TransportException`
with the failure reason `PipelineFailure.BadResponse`.

The ES|QL requests send the JSON `Accept` header by default. A request that sets `Format` to another format, for example
`EsqlFormat.Csv`, gets a response with the content type of that format. Set the matching `Accept` header on such a
request, or `*/*` to accept any type:

```csharp
using var response = await client.Esql.QueryAsync(r => r
    .Query("FROM my-index | LIMIT 10")
    .Format(EsqlFormat.Csv)
    .RequestConfiguration(c => c.Accept("text/csv")));
```

#### 6. Removed and internal transport types [6-removed-types]

**Impact**: Low.

`DynamicResponse`, `ElasticsearchDynamicResponse`, `DynamicDictionary` and `DynamicValue` are removed; use `JsonResponse` or `ElasticsearchJsonResponse`. `ApiCallDetails.ResponseMimeType` is removed; use `ResponseContentType`. `RequestPipeline`, `RequestPipelineFactory`, `ITransportConfiguration.PipelineProvider`, `SemVersion` and `VersionInfo` are internal. `ITransportConfiguration` has a new `OnNodeStateChanged` member, and `ResponseFactory` and response builders return a `ValueTask`. These only affect code that implements those types.

#### 7. New member on `IBulkAllRequest<T>` [7-bulkall-request-member]

**Impact**: Low.

`IBulkAllRequest<T>` has the new property `MaxRequestBytes`, which holds the size limit of a bulk request body. A class
of your own that implements the interface must add the property. Return `null` to keep the requests without a limit.
`BulkAllRequest<T>` and `BulkAllRequestDescriptor<T>` have the member already.

## 9.3.5 [elasticsearch-net-client-935-breaking-changes]

### Overview

- [1. Binary-response endpoints now return `ElasticsearchStreamResponse`](#1-binary-response-endpoints)
- [2. Default `Accept` header on `SearchMvtRequest`](#2-search-mvt-accept-header)
- [3. ES|QL `QueryAsStreamAsync` return type](#3-esql-querystream-return-type)

### Breaking changes

#### 1. Binary-response endpoints now return `ElasticsearchStreamResponse` [1-binary-response-endpoints]

**Impact**: Medium.

Endpoints whose response bodies are binary (`search_mvt`) or that the client intentionally exposes as streams (ES|QL, streaming Inference) now return `Elastic.Transport.Products.Elasticsearch.ElasticsearchStreamResponse` instead of endpoint-specific response classes.

The following response types have been removed:

- `Elastic.Clients.Elasticsearch.SearchMvtResponse`
- `Elastic.Clients.Elasticsearch.Esql.EsqlQueryResponse`
- `Elastic.Clients.Elasticsearch.Esql.AsyncQueryResponse`
- `Elastic.Clients.Elasticsearch.Esql.AsyncQueryGetResponse`
- `Elastic.Clients.Elasticsearch.Esql.AsyncQueryStopResponse`
- `Elastic.Clients.Elasticsearch.Inference.ChatCompletionUnifiedResponse`
- `Elastic.Clients.Elasticsearch.Inference.StreamCompletionResponse`

All sync and async overloads of the following client methods now return `ElasticsearchStreamResponse` / `Task<ElasticsearchStreamResponse>`:

- `ElasticsearchClient.SearchMvt` / `SearchMvtAsync`
- `EsqlNamespacedClient.Query` / `QueryAsync`
- `EsqlNamespacedClient.AsyncQuery` / `AsyncQueryAsync`
- `EsqlNamespacedClient.AsyncQueryGet` / `AsyncQueryGetAsync`
- `EsqlNamespacedClient.AsyncQueryStop` / `AsyncQueryStopAsync`
- `InferenceNamespacedClient.ChatCompletionUnified` / `ChatCompletionUnifiedAsync`
- `InferenceNamespacedClient.StreamCompletion` / `StreamCompletionAsync`

Replace `response.Data` (previously a `byte[]`) with `response.Body` (`System.IO.Stream`). The response owns the stream, so disposing the response disposes the stream — no separate disposal of `Body` is required.

```csharp
// 9.3.4 and below
SearchMvtResponse response = await client.SearchMvtAsync(req);
byte[] tile = response.Data;

// 9.3.5
using var response = await client.SearchMvtAsync(req);
Stream tile = response.Body;
```

`Elastic.Clients.Elasticsearch` now requires `Elastic.Transport >= 0.16.0` (previously `0.15.1`); `ElasticsearchStreamResponse` was introduced in transport 0.16.0.

#### 2. Default `Accept` header on `SearchMvtRequest` [2-search-mvt-accept-header]

**Impact**: Low.

`SearchMvtRequest` now overrides the inherited `IRequestConfiguration? RequestConfiguration` property. The getter returns a static default (`new RequestConfiguration { Accept = "application/vnd.mapbox-vector-tile" }`) when the user has not assigned a value. The setter still forwards to the base class, so user-assigned values take precedence.

Code that read `request.RequestConfiguration` and expected `null` when nothing was assigned will now observe the default singleton instead.

No `Accept` override is emitted for ES|QL or Inference request types; the transport default (`application/json`) continues to apply to them.

#### 3. ES|QL `QueryAsStreamAsync` return type [3-esql-querystream-return-type]

**Impact**: Low.

`EsqlNamespacedClient.QueryAsStreamAsync` (both the generic `<TDocument>` and the non-generic overload) return type changed from `Task<Elastic.Transport.StreamResponse>` to `Task<Elastic.Transport.Products.Elasticsearch.ElasticsearchStreamResponse>`. `ElasticsearchStreamResponse` is a drop-in replacement with the same `Body` (`System.IO.Stream`) property, additionally exposing `IsValidResponse`, `ElasticsearchServerError`, `ElasticsearchWarnings`, `ApiCallDetails`, and `DebugInformation`.

## 9.1.8 [elasticsearch-net-client-918-breaking-changes]

### Overview

- [1. Improved usability of `CompositeAggregation`](#1-composite-aggregation)

### Breaking changes

#### 1. Improved usability of `CompositeAggregation` [#1-composite-aggregation]

**Impact**: Low.

The type of the `Sources` property has been changed from `ICollection<IDictionary<string, CompositeAggregationSource>>` to `ICollection<KeyValuePair<string, CompositeAggregationSource>>`. This corresponds to the Elasticsearch standard for modeling ordered dictionaries in the REST API.

`CompositeAggregationSource` is now also a container (similar to `Aggregation`, `Query`, etc.). This change improves usability due to specialized code generation. For example, implicit conversion operators from all existing variants (`CompositeTermsAggregation`, `CompositeHistogramAggregation`, etc.) to `CompositeAggregationSource` are now generated.

As a consequence, the object initializer syntax changes as follows:

```csharp
// 9.1.7 and below

var request = new SearchRequest
{
    Aggregations = new Dictionary<string, Aggregation>
    {
        { "my_composite", new CompositeAggregation
        {
            Sources =
            [
                new Dictionary<string, CompositeAggregationSource>
                {
                    { "my_terms", new CompositeAggregationSource
                    {
                        Terms = new CompositeTermsAggregation
                        {
                            // ...
                        }
                    }}
                },
                new Dictionary<string, CompositeAggregationSource>
                {
                    { "my_histo", new CompositeAggregationSource
                    {
                        Histogram = new CompositeHistogramAggregation(0.5)
                        {
                            // ...
                        }
                    }}
                }
            ]
        }}
    }
};

// 9.1.8 and above

var request = new SearchRequest
{
    Aggregations = new Dictionary<string, Aggregation>
    {
        { "my_composite", new CompositeAggregation
        {
            Sources =
            [
                new KeyValuePair<string, CompositeAggregationSource>(
                    "my_terms",
                    new CompositeTermsAggregation <1>
                    {
                        // ...
                    }
                ),
                new KeyValuePair<string, CompositeAggregationSource>(
                    "my_histo",
                    new CompositeHistogramAggregation(0.5) <2>
                    {
                        // ...
                    }
                )
            ]
        }}
    }
};
```

1. Implicit conversion from `CompositeTermsAggregation` to `CompositeAggregationSource`.
2. Implicit conversion from `CompositeHistogramAggregation` to `CompositeAggregationSource`.

In addition, this change allows optimized Fluent syntax to be generated, which ultimately avoids a previously existing ambiguity:

```csharp
// 9.1.7 and below

var descriptor = new SearchRequestDescriptor()
    .Aggregations(aggs => aggs
        .Add("my_composize", agg => agg
            .Composite(composite => composite
                .Sources( <1>
                    x => x.Add("my_terms", x => x.Terms(/* ... */)), <2>
                    x => x.Add("my_histo", x => x.Histogram(/* ... */)) <3>
                )
            )
        )
    );

// 9.1.8 and above

var descriptor = new SearchRequestDescriptor()
    .Aggregations(aggs => aggs
        .Add("my_composize", agg => agg
            .Composite(composite => composite
                .Sources(sources => sources
                    .Add("my_terms", x => x.Terms(/* ... */))
                    .Add("my_histo", x => x.Histogram(/* ... */))
                )
            )
        )
    );
```

1. This is the `params` overload that initializes the `Sources` collection with multiple entries.
2. Add dictionary item 1 that contains a single `Terms` aggregation entry.
3. Add dictionary item 2 that contains a single `Histogram` aggregation entry.

The old syntax was tricky because the 9.1.8 example also compiled successfully, but the `.Add` referred to the first dictionary both times. This ultimately resulted in a list with only one dictionary, which had multiple entries, and thus an invalid request.

## 9.1.1 [elasticsearch-net-client-911-breaking-changes]

### Overview

- [1. Improved usability of `Percentiles` aggregation results](#1-percentiles-aggregate)

### Breaking changes

#### 1. Improved usability of `Percentiles` aggregation results [#1-percentiles-aggregate]

**Impact**: Low.

The type of the `Values` property for the following classes got changed from the `Percentiles` union to a simple `PercentilesItem` collection:

- `HdrPercentilesAggregate`
- `HdrPercentileRanksAggregate`
- `TDigestPercentilesAggregate`
- `TDigestPercentileRanksAggregate`
- `PercentilesBucketAggregate`

The `Percentiles` union type got removed as it's no longer used.

## 9.0.0 [elasticsearch-net-client-900-breaking-changes]

### Overview

- [1. Container types](#1-container-types)
- [2. Removal of certain generic request descriptors](#2-removal-of-certain-generic-request-descriptors)
- [3. Removal of certain descriptor constructors and related request APIs](#3-removal-of-certain-descriptor-constructors-and-related-request-apis)
- [4. Date / Time / Duration values](#4-date-time-duration-values)
- [5. `ExtendedBounds`](#5-extendedbounds)
- [6. `Field.Format`](#6-fieldformat)
- [7. `Field`/`Fields` semantics](#7-fieldfields-semantics)
- [8. `FieldValue`](#8-fieldvalue)
- [9. `FieldSort`](#9-fieldsort)
- [10. Descriptor types `class` -\> `struct`](#10-descriptor-types-class-struct)

### Breaking changes

#### 1. Container types [1-container-types]

**Impact**: High.

Container types now use regular properties for their variants instead of static factory methods ([read more](index.md#7-improved-container-design)).

This change primarily affects the `Query` and `Aggregation` types.

```csharp
// 8.x
new SearchRequest
{
    Query = Query.MatchAll(
        new MatchAllQuery
        {
        }
    )
};

// 9.0
new SearchRequest
{
    Query = new Query
    {
        MatchAll = new MatchAllQuery
        {
        }
    }
};
```

Previously required methods like e.g. `TryGet<TVariant>(out)` have been removed.

The new recommended way of inspecting container types is to use simple pattern matching:

```csharp
var query = new Query();

if (query.Nested is { } nested)
{
    // We have a nested query.
}
```

#### 2. Removal of certain generic request descriptors [2-removal-of-certain-generic-request-descriptors]

**Impact**: High.

Removed the generic version of some request descriptors for which the corresponding requests do not contain inferrable properties.

These descriptors were generated unintentionally.

When migrating, the generic type parameter must be removed from the type, e.g., `AsyncSearchStatusRequestDescriptor<TDocument>` should become just `AsyncSearchStatusRequestDescriptor`.

List of affected descriptors:

- `AsyncQueryDeleteRequestDescriptor<TDocument>`
- `AsyncQueryGetRequestDescriptor<TDocument>`
- `AsyncSearchStatusRequestDescriptor<TDocument>`
- `DatabaseConfigurationDescriptor<TDocument>`
- `DatabaseConfigurationFullDescriptor<TDocument>`
- `DeleteAsyncRequestDescriptor<TDocument>`
- `DeleteAsyncSearchRequestDescriptor<TDocument>`
- `DeleteDataFrameAnalyticsRequestDescriptor<TDocument>`
- `DeleteGeoipDatabaseRequestDescriptor<TDocument>`
- `DeleteIpLocationDatabaseRequestDescriptor<TDocument>`
- `DeleteJobRequestDescriptor<TDocument>`
- `DeletePipelineRequestDescriptor<TDocument>`
- `DeleteScriptRequestDescriptor<TDocument>`
- `DeleteSynonymRequestDescriptor<TDocument>`
- `EqlDeleteRequestDescriptor<TDocument>`
- `EqlGetRequestDescriptor<TDocument>`
- `GetAsyncRequestDescriptor<TDocument>`
- `GetAsyncSearchRequestDescriptor<TDocument>`
- `GetAsyncStatusRequestDescriptor<TDocument>`
- `GetDataFrameAnalyticsRequestDescriptor<TDocument>`
- `GetDataFrameAnalyticsStatsRequestDescriptor<TDocument>`
- `GetEqlStatusRequestDescriptor<TDocument>`
- `GetGeoipDatabaseRequestDescriptor<TDocument>`
- `GetIpLocationDatabaseRequestDescriptor<TDocument>`
- `GetJobsRequestDescriptor<TDocument>`
- `GetPipelineRequestDescriptor<TDocument>`
- `GetRollupCapsRequestDescriptor<TDocument>`
- `GetRollupIndexCapsRequestDescriptor<TDocument>`
- `GetScriptRequestDescriptor<TDocument>`
- `GetSynonymRequestDescriptor<TDocument>`
- `IndexModifyDataStreamActionDescriptor<TDocument>`
- `PreprocessorDescriptor<TDocument>`
- `PutGeoipDatabaseRequestDescriptor<TDocument>`
- `PutIpLocationDatabaseRequestDescriptor<TDocument>`
- `PutScriptRequestDescriptor<TDocument>`
- `PutSynonymRequestDescriptor<TDocument>`
- `QueryVectorBuilderDescriptor<TDocument>`
- `RankDescriptor<TDocument>`
- `RenderSearchTemplateRequestDescriptor<TDocument>`
- `SmoothingModelDescriptor<TDocument>`
- `StartDataFrameAnalyticsRequestDescriptor<TDocument>`
- `StartJobRequestDescriptor<TDocument>`
- `StopDataFrameAnalyticsRequestDescriptor<TDocument>`
- `StopJobRequestDescriptor<TDocument>`
- `TokenizationConfigDescriptor<TDocument>`
- `UpdateDataFrameAnalyticsRequestDescriptor<TDocument>`

#### 3. Removal of certain descriptor constructors and related request APIs [3-removal-of-certain-descriptor-constructors-and-related-request-apis]

**Impact**: High.

Removed `(TDocument, IndexName)` descriptor constructors and related request APIs for all requests with `IndexName` and `Id` path parameters.

For example:

```csharp
// 8.x
public IndexRequestDescriptor(TDocument document, IndexName index, Id? id) { }
public IndexRequestDescriptor(TDocument document, IndexName index) { }
public IndexRequestDescriptor(TDocument document, Id? id) { }
public IndexRequestDescriptor(TDocument document) { }

// 9.0
public IndexRequestDescriptor(TDocument document, IndexName index, Id? id) { }
public IndexRequestDescriptor(TDocument document, Id? id) { }
public IndexRequestDescriptor(TDocument document) { }
```

These overloads caused invocation ambiguities since both, `IndexName` and `Id` implement implicit conversion operators from `string`.

Alternative with same semantics:

```csharp
// Descriptor constructor.
new IndexRequestDescriptor(document, "my_index", Id.From(document));

// Request API method.
await client.IndexAsync(document, "my_index", Id.From(document), ...);
```

#### 4. Date / Time / Duration values [4-date-time-duration-values]

**Impact**: High.

In places where previously `long` or `double` was used to represent a date/time/duration value, `DateTimeOffset` or `TimeSpan` is now used instead.

#### 5. `ExtendedBounds` [5-extendedbounds]

**Impact**: High.

Removed `ExtendedBoundsDate`/`ExtendedBoundsDateDescriptor`, `ExtendedBoundsFloat`/`ExtendedBoundsFloatDescriptor`.

Replaced by `ExtendedBounds<T>`, `ExtendedBoundsOfFieldDateMathDescriptor`, and `ExtendedBoundsOfDoubleDescriptor`.

#### 6. `Field.Format` [6-fieldformat]

**Impact**: Low.

Removed `Field.Format` property and corresponding constructor and inferrer overloads.

This property has not been used for some time (replaced by the `FieldAndFormat` type).

#### 7. `Field`/`Fields` semantics [7-fieldfields-semantics]

**Impact**: Low.

`Field`/`Fields` static factory methods and conversion operators no longer return nullable references but throw exceptions instead (`Field`) if the input `string`/`Expression`/`PropertyInfo` argument is `null`.

This makes implicit conversions to `Field` more user-friendly without requiring the null-forgiveness operator (`!`) ([read more](index.md#5-field-name-inference)).

#### 8. `FieldValue` [8-fieldvalue]

**Impact**: Low.

Removed `FieldValue.IsLazyDocument`, `FieldValue.IsComposite`, and the corresponding members in the `FieldValue.ValueKind` enum.

These values have not been used for some time.

#### 9. `FieldSort` [9-fieldsort]

**Impact**: High.

Removed `FieldSort` parameterless constructor.

Please use the new constructor instead:

```csharp
public FieldSort(Elastic.Clients.Elasticsearch.Field field)
```

**Impact**: Low.

Removed static `FieldSort.Empty` member.

Sorting got reworked which makes this member obsolete ([read more](index.md#8-sorting)).

#### 10. Descriptor types `class` -> `struct` [10-descriptor-types-class-struct]

**Impact**: Low.

All descriptor types are now implemented as `struct` instead of `class`.
