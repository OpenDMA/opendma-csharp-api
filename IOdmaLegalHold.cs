using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// A LegalHold describes a legal hold and its relationships to the objects currently subject to that hold.
    /// </summary>
    public interface IOdmaLegalHold : IOdmaObject
    {

        /// <summary>
        /// Display title of the hold.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_HOLDTITLE).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_HOLDTITLE).Value</c>.
        /// 
        /// Property opendma:HoldTitle: String
        /// [SingleValue] [Writable] [Required]
        /// </summary>
        string HoldTitle { get; set; }

        /// <summary>
        /// Explanatory text describing the reason, case, or purpose of the hold.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_HOLDDESCRIPTION).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_HOLDDESCRIPTION).Value</c>.
        /// 
        /// Property opendma:HoldDescription: String
        /// [SingleValue] [Writable] [Optional]
        /// </summary>
        string? HoldDescription { get; set; }

        /// <summary>
        /// Set of objects currently subject to the hold.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_HOLDOBJECTS).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_HOLDOBJECTS).Value</c>.
        /// 
        /// Property opendma:HoldObjects: Reference to Holdable (opendma)
        /// [MultiValue] [ReadOnly] [Optional]
        /// </summary>
        IEnumerable<IOdmaHoldable> HoldObjects { get; }

        /// <summary>
        /// Set of links between this Hold and the objects under hold.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_HOLDLINKS).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_HOLDLINKS).Value</c>.
        /// 
        /// Property opendma:HoldLinks: Reference to HoldLink (opendma)
        /// [MultiValue] [ReadOnly] [Optional]
        /// </summary>
        IEnumerable<IOdmaHoldLink> HoldLinks { get; }

    }

}
