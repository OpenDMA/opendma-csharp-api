using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// A HoldLink represents the link between a legal hold and an object subject to that hold.
    /// </summary>
    public interface IOdmaHoldLink : IOdmaObject
    {

        /// <summary>
        /// The Legal Hold that owns this Link.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_LEGALHOLD).GetReference()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_LEGALHOLD).Value</c>.
        /// 
        /// Property opendma:LegalHold: Reference to LegalHold (opendma)
        /// [SingleValue] [Writable] [Required]
        /// </summary>
        IOdmaLegalHold LegalHold { get; set; }

        /// <summary>
        /// The object under legal hold.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_HOLDOBJECT).GetReference()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_HOLDOBJECT).Value</c>.
        /// 
        /// Property opendma:HoldObject: Reference to Holdable (opendma)
        /// [SingleValue] [Writable] [Required]
        /// </summary>
        IOdmaHoldable HoldObject { get; set; }

    }

}
