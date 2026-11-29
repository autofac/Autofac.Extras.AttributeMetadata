// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Reflection;
using Autofac.Extras.AttributeMetadata.Specification.Test.Stubs;
using Autofac.Features.Metadata;
using Autofac.Integration.Mef;

namespace Autofac.Extras.AttributeMetadata.Specification.Test;

public class WithAttributedMetadataTests
{
    [Fact]
    public void MetadataFromAssemblyScanningRegistration()
    {
        // The single registration overload must not make the assembly scanning overload ambiguous.
        var builder = new ContainerBuilder();
        builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
            .As<IReflectedComponent>()
            .WithAttributedMetadata();

        var item = builder.Build().Resolve<Meta<IReflectedComponent>>();

        Assert.Equal("Hello", item.Metadata["Data"]);
    }

    [Fact]
    public void MetadataFromGenericTypeRegistration()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<ReflectedComponent>().As<IReflectedComponent>().WithAttributedMetadata();

        var item = builder.Build().Resolve<Meta<IReflectedComponent>>();

        Assert.Equal("Hello", item.Metadata["Data"]);
    }

    [Fact]
    public void MetadataFromNonGenericTypeRegistration()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType(typeof(ReflectedComponent)).As<IReflectedComponent>().WithAttributedMetadata();

        var item = builder.Build().Resolve<Meta<IReflectedComponent>>();

        Assert.Equal("Hello", item.Metadata["Data"]);
    }

    [Fact]
    public void MetadataFromRegistrationWithAttributedMetadataModule()
    {
        // The module skips keys that are already present, so metadata is applied once even though
        // both the module and the extension target the same registration.
        var builder = new ContainerBuilder();
        builder.RegisterModule<AttributedMetadataModule>();
        builder.RegisterType<ReflectedComponent>().As<IReflectedComponent>().WithAttributedMetadata();

        var item = builder.Build().Resolve<Meta<IReflectedComponent>>();

        Assert.Equal("Hello", item.Metadata["Data"]);
    }

    [Fact]
    public void MetadataFromTypedViewAssemblyScanning()
    {
        var builder = new ContainerBuilder();
        builder.RegisterMetadataRegistrationSources();
        builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
            .As<ITypedComponent>()
            .WithAttributedMetadata<IDataAndCountView>();

        var items = builder.Build().Resolve<IEnumerable<Lazy<ITypedComponent, IDataAndCountView>>>();

        Assert.Single(items, p => p.Metadata.Data == "Hello" && p.Metadata.Count == 42);
    }
}
