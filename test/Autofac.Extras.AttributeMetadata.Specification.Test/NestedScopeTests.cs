// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Extras.AttributeMetadata.Specification.Test.Stubs;
using Autofac.Features.Metadata;

namespace Autofac.Extras.AttributeMetadata.Specification.Test;

public class NestedScopeTests
{
    private interface INestedScopeComponent
    {
    }

    [Data("ParentLifetime")]
    private sealed class NestedScopeComponent : INestedScopeComponent
    {
    }

    [Fact]
    public void AttachToComponentRegistration_NestedLifetimeScope()
    {
        // A child scope sees parent registrations wrapped in registrations that share the parent's
        // metadata dictionary, so the module must not attempt to add the same keys twice.
        var builder = new ContainerBuilder();
        builder.RegisterModule<AttributedMetadataModule>();
        builder.RegisterType<NestedScopeComponent>().As<INestedScopeComponent>();
        var container = builder.Build();

        using var lifetimeScope = container.BeginLifetimeScope(x => x.RegisterType<NestedScopeComponent>());
        var exception = Record.Exception(() => lifetimeScope.Resolve<Meta<INestedScopeComponent>>());

        Assert.Null(exception);
    }
}
