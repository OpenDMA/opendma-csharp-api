using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// The EffectiveAccess aspect exposes read permissions for an individual object. A user has read access if its user ID or one of its group IDs is contained in ReadAllowedPrincipals, but none of them is contained in ReadDeniedPrincipals.
    /// </summary>
    public interface IOdmaEffectiveAccess : IOdmaObject
    {

        /// <summary>
        /// Set of principal IDs with read access to this object.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_READALLOWEDPRINCIPALS).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_READALLOWEDPRINCIPALS).Value</c>.
        /// 
        /// Property opendma:ReadAllowedPrincipals: String
        /// [MultiValue] [ReadOnly] [Optional]
        /// </summary>
        IList<string> ReadAllowedPrincipals { get; }

        /// <summary>
        /// Set of principal IDs which are explicitly denied read access to this object.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_READDENIEDPRINCIPALS).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_READDENIEDPRINCIPALS).Value</c>.
        /// 
        /// Property opendma:ReadDeniedPrincipals: String
        /// [MultiValue] [ReadOnly] [Optional]
        /// </summary>
        IList<string> ReadDeniedPrincipals { get; }

    }

}
