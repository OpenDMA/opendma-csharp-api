using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// The Holdable aspect exposes the legal holds an object is currently subject to and the corresponding hold links.
    /// </summary>
    public interface IOdmaHoldable : IOdmaObject
    {

        /// <summary>
        /// The set of Legal Holds this object is currently subject to.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_APPLIEDLEGALHOLDS).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_APPLIEDLEGALHOLDS).Value</c>.
        /// 
        /// Property opendma:AppliedLegalHolds: Reference to LegalHold (opendma)
        /// [MultiValue] [ReadOnly] [Optional]
        /// </summary>
        IEnumerable<IOdmaLegalHold> AppliedLegalHolds { get; }

        /// <summary>
        /// Set of links between this object and the Holds this object is subject to.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_LEGALHOLDLINKS).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_LEGALHOLDLINKS).Value</c>.
        /// 
        /// Property opendma:LegalHoldLinks: Reference to HoldLink (opendma)
        /// [MultiValue] [ReadOnly] [Optional]
        /// </summary>
        IEnumerable<IOdmaHoldLink> LegalHoldLinks { get; }

    }

}
