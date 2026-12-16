using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// The Folder specific version of the <see cref="OdmaContainer"/> interface
    /// offering short-cuts to all defined OpenDMA properties.
    ///
    /// A Folder is an extension of the Container forming one single rooted loop-free tree.
    /// </summary>
    public interface IOdmaFolder : IOdmaContainer
    {

        /// <summary>
        /// The parent folder this folder is contained in.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_PARENT).GetReference()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_PARENT).Value</c>.
        /// 
        /// Property opendma:Parent: Reference to Folder (opendma)
        /// [SingleValue] [Writable] [Optional]
        /// Following this property from folder object to folder object will ultimately lead to the single root folder of the Repository. This is the only folder having a null value for this property
        /// </summary>
        IOdmaFolder? Parent { get; set; }

        /// <summary>
        /// Set of folders considered subfolders of this folder.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_SUBFOLDERS).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_SUBFOLDERS).Value</c>.
        /// 
        /// Property opendma:SubFolders: Reference to Folder (opendma)
        /// [MultiValue] [ReadOnly] [Optional]
        /// Folders whose opendma:Parent references this folder should appear in this set. It may also contain folders with a different opendma:Parent to represent secondary or alternative parent relationships. The graph formed by all opendma:SubFolders references must be acyclic: no folder may be reachable from itself by following these references. A traversal may encounter the same folder through multiple paths. It is undefined whether these folders also appear in opendma:Containees or have corresponding association objects in opendma:Associations.
        /// </summary>
        IEnumerable<IOdmaFolder> SubFolders { get; }

    }

}
