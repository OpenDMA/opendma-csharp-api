using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// The CompositeDocument specific version of the <see cref="OdmaDocument"/> interface
    /// offering short-cuts to all defined OpenDMA properties.
    ///
    /// A CompositeDocument extends Document with relationships to component documents. ComponentLinks is the authoritative relationship; Components is a derived property for convenience. Component links are not guaranteed to be loop free.
    /// </summary>
    public interface IOdmaCompositeDocument : IOdmaDocument
    {

        /// <summary>
        /// Set of directly contained/referenced child documents.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_COMPONENTS).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_COMPONENTS).Value</c>.
        /// 
        /// Property opendma:Components: Reference to Document (opendma)
        /// [MultiValue] [ReadOnly] [Optional]
        /// This is a derived convenience property. The authoritative relationships are exposed by opendma:ComponentLinks.
        /// </summary>
        IEnumerable<IOdmaDocument> Components { get; }

        /// <summary>
        /// Set of links between this Composite Document and the contained documents.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_COMPONENTLINKS).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_COMPONENTLINKS).Value</c>.
        /// 
        /// Property opendma:ComponentLinks: Reference to ComponentLink (opendma)
        /// [MultiValue] [ReadOnly] [Optional]
        /// These links define the authoritative component relationships. They are not guaranteed to be loop free.
        /// </summary>
        IEnumerable<IOdmaComponentLink> ComponentLinks { get; }

    }

}
