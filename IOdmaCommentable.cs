using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// The Commentable aspect exposes the notes associated with an object.
    /// </summary>
    public interface IOdmaCommentable : IOdmaObject
    {

        /// <summary>
        /// Set of notes associated with this object.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_NOTES).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_NOTES).Value</c>.
        /// 
        /// Property opendma:Notes: Reference to Note (opendma)
        /// [MultiValue] [ReadOnly] [Optional]
        /// </summary>
        IEnumerable<IOdmaNote> Notes { get; }

    }

}
