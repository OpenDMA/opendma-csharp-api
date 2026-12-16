using Castle.DynamicProxy;
using System;
using System.Collections.Generic;

namespace OpenDMA.Api
{
    public static class OdmaProxyFactory
    {
        private static readonly ProxyGenerator _proxyGenerator = new ProxyGenerator();
        private static readonly Dictionary<OdmaQName, Type> INTERFACE_DICT = new Dictionary<OdmaQName, Type>();

        static OdmaProxyFactory()
        {
            INTERFACE_DICT[OdmaCommonNames.CLASS_CLASS] = typeof(IOdmaClass);
            INTERFACE_DICT[OdmaCommonNames.CLASS_PROPERTYINFO] = typeof(IOdmaPropertyInfo);
            INTERFACE_DICT[OdmaCommonNames.CLASS_CHOICEVALUE] = typeof(IOdmaChoiceValue);
            INTERFACE_DICT[OdmaCommonNames.CLASS_REPOSITORY] = typeof(IOdmaRepository);
            INTERFACE_DICT[OdmaCommonNames.CLASS_AUDITSTAMPED] = typeof(IOdmaAuditStamped);
            INTERFACE_DICT[OdmaCommonNames.CLASS_DOCUMENT] = typeof(IOdmaDocument);
            INTERFACE_DICT[OdmaCommonNames.CLASS_CONTENTELEMENT] = typeof(IOdmaContentElement);
            INTERFACE_DICT[OdmaCommonNames.CLASS_DATACONTENTELEMENT] = typeof(IOdmaDataContentElement);
            INTERFACE_DICT[OdmaCommonNames.CLASS_REFERENCECONTENTELEMENT] = typeof(IOdmaReferenceContentElement);
            INTERFACE_DICT[OdmaCommonNames.CLASS_VERSIONCOLLECTION] = typeof(IOdmaVersionCollection);
            INTERFACE_DICT[OdmaCommonNames.CLASS_CONTAINER] = typeof(IOdmaContainer);
            INTERFACE_DICT[OdmaCommonNames.CLASS_FOLDER] = typeof(IOdmaFolder);
            INTERFACE_DICT[OdmaCommonNames.CLASS_CONTAINABLE] = typeof(IOdmaContainable);
            INTERFACE_DICT[OdmaCommonNames.CLASS_ASSOCIATION] = typeof(IOdmaAssociation);
            INTERFACE_DICT[OdmaCommonNames.CLASS_COMPOSITEDOCUMENT] = typeof(IOdmaCompositeDocument);
            INTERFACE_DICT[OdmaCommonNames.CLASS_COMPONENTLINK] = typeof(IOdmaComponentLink);
            INTERFACE_DICT[OdmaCommonNames.CLASS_LEGALHOLD] = typeof(IOdmaLegalHold);
            INTERFACE_DICT[OdmaCommonNames.CLASS_HOLDLINK] = typeof(IOdmaHoldLink);
            INTERFACE_DICT[OdmaCommonNames.CLASS_HOLDABLE] = typeof(IOdmaHoldable);
            INTERFACE_DICT[OdmaCommonNames.CLASS_NOTE] = typeof(IOdmaNote);
            INTERFACE_DICT[OdmaCommonNames.CLASS_COMMENTABLE] = typeof(IOdmaCommentable);
            INTERFACE_DICT[OdmaCommonNames.CLASS_ANNOTATION] = typeof(IOdmaAnnotation);
            INTERFACE_DICT[OdmaCommonNames.CLASS_ANNOTATABLE] = typeof(IOdmaAnnotatable);
            INTERFACE_DICT[OdmaCommonNames.CLASS_RENDITIONABLE] = typeof(IOdmaRenditionable);
            INTERFACE_DICT[OdmaCommonNames.CLASS_RENDITION] = typeof(IOdmaRendition);
            INTERFACE_DICT[OdmaCommonNames.CLASS_EFFECTIVEACCESS] = typeof(IOdmaEffectiveAccess);
            INTERFACE_DICT[OdmaCommonNames.CLASS_TYPEBASEDACCESS] = typeof(IOdmaTypeBasedAccess);
            INTERFACE_DICT[OdmaCommonNames.CLASS_SEARCHTEMPLATE] = typeof(IOdmaSearchTemplate);
        }

        public static IOdmaObject CreateProxy(IOdmaCoreObject coreObject, List<OdmaQName> classNames)
        {
            var interfaces = new List<Type>();

            foreach (var className in classNames)
            {
                if (INTERFACE_DICT.TryGetValue(className, out Type? iface))
                {
                    interfaces.Add(iface);
                }
            }

            // Create the proxy with all mapped interfaces
            var proxy = _proxyGenerator.CreateInterfaceProxyWithoutTarget(
                typeof(IOdmaObject),
                interfaces.ToArray(),
                new OdmaProxyInterceptor(coreObject)
            );

            return (IOdmaObject)proxy;
        }
    }
}
