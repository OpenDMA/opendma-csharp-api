using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// The TypeBasedAccess aspect is applied to opendma:Class instances to expose read permissions for instances of that class. A user has read access if its user ID or one of its group IDs is contained in InstanceReadAllowedPrincipals, but none of them is contained in InstanceReadDeniedPrincipals. InstanceAccessEvaluationMode determines whether item-based or type-based permissions are evaluated.
    /// </summary>
    public interface IOdmaTypeBasedAccess : IOdmaObject
    {

        /// <summary>
        /// Set of principal IDs with read access to instances of this class.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_INSTANCEREADALLOWEDPRINCIPALS).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_INSTANCEREADALLOWEDPRINCIPALS).Value</c>.
        /// 
        /// Property opendma:InstanceReadAllowedPrincipals: String
        /// [MultiValue] [ReadOnly] [Optional]
        /// </summary>
        IList<string> InstanceReadAllowedPrincipals { get; }

        /// <summary>
        /// Set of principal IDs which are explicitly denied read access to instances of this class.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_INSTANCEREADDENIEDPRINCIPALS).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_INSTANCEREADDENIEDPRINCIPALS).Value</c>.
        /// 
        /// Property opendma:InstanceReadDeniedPrincipals: String
        /// [MultiValue] [ReadOnly] [Optional]
        /// </summary>
        IList<string> InstanceReadDeniedPrincipals { get; }

        /// <summary>
        /// Defines how EffectiveAccess and TypeBasedAccess are evaluated in access decisions.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_INSTANCEACCESSEVALUATIONMODE).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_INSTANCEACCESSEVALUATIONMODE).Value</c>.
        /// 
        /// Property opendma:InstanceAccessEvaluationMode: String
        /// [SingleValue] [ReadOnly] [Required]
        /// The value "item" uses only opendma:EffectiveAccess and ignores opendma:TypeBasedAccess. The value "type" uses only opendma:TypeBasedAccess and ignores opendma:EffectiveAccess.
        /// </summary>
        string InstanceAccessEvaluationMode { get; }

    }

}
