// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

#nullable enable

using System.Collections.Generic;
using System.Text;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.TransformManagement;
using Elastic.Transport;
using FluentAssertions;
using Xunit;

namespace Tests.TransformManagement;

public sealed class UpdateTransformRetentionPolicyTests
{
	private static readonly ElasticsearchClient Client = new(new ElasticsearchClientSettings(
			new InMemoryRequestInvoker("{}"u8.ToArray(),
				headers: new Dictionary<string, IEnumerable<string>> { ["x-elastic-product"] = ["Elasticsearch"] }))
		.DisableDirectStreaming());

	[Fact]
	public void UpdateTransform_WhenTheRetentionPolicyIsNull_SendsNull()
	{
		var response = Client.TransformManagement.UpdateTransform("my-transform", d => d
			.RetentionPolicy(ValueOrNull.Null));

		Body(response).Should().Be("""{"retention_policy":null}""");
	}

	[Fact]
	public void UpdateTransform_WhenTheRetentionPolicyIsAValue_SendsTheValue()
	{
		var response = Client.TransformManagement.UpdateTransform(new UpdateTransformRequest("my-transform")
		{
			RetentionPolicy = new RetentionPolicy
			{
				Time = new TimeRetentionPolicy { Field = "timestamp", MaxAge = "30d" }
			}
		});

		Body(response).Should().Be("""{"retention_policy":{"time":{"field":"timestamp","max_age":"30d"}}}""");
	}

	[Fact]
	public void UpdateTransform_WhenTheRetentionPolicyIsNotSet_SendsNoRetentionPolicy()
	{
		var response = Client.TransformManagement.UpdateTransform(new UpdateTransformRequest("my-transform")
		{
			RetentionPolicy = default(ValueOrNull<RetentionPolicy>)
		});

		Body(response).Should().Be("{}");
	}

	[Fact]
	public void UpdateTransform_WhenTheSetterGetsANullVariable_SendsNoRetentionPolicy()
	{
		RetentionPolicy? policy = null;

		var response = Client.TransformManagement.UpdateTransform("my-transform", d => d
			.RetentionPolicy(policy));

		Body(response).Should().Be("{}");
	}

	[Fact]
	public void UpdateTransform_WhenTheSetterGetsABareNull_SendsNoRetentionPolicy()
	{
		var response = Client.TransformManagement.UpdateTransform("my-transform", d => d
			.RetentionPolicy(null));

		Body(response).Should().Be("{}");
	}

	[Fact]
	public void UpdateTransform_WhenTheSetterGetsAWrapperThatIsNull_SendsNull()
	{
		ValueOrNull<RetentionPolicy>? wrapper = ValueOrNull.Null;

		var response = Client.TransformManagement.UpdateTransform("my-transform", d => d
			.RetentionPolicy(wrapper));

		Body(response).Should().Be("""{"retention_policy":null}""");
	}

	private static string Body(UpdateTransformResponse response) =>
		Encoding.UTF8.GetString(response.ApiCallDetails.RequestBodyInBytes!);
}
