using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class SkinnedMeshHigLight : MonoBehaviour
{
    [SerializeField] List<SkinnedMeshRenderer> meshesToHigLight;
    [SerializeField] Material originalMaterial;
    [SerializeField] Material highlightMaterial;
    [SerializeField] Material HairoriginalMaterial;
    [SerializeField] Material HairhighlightMaterial;

    public void HighLightMesh(bool higlight)
    {
        foreach (var mesh in meshesToHigLight)
        {
            if (higlight)
            {
                if (mesh.tag=="body")
                {
                    mesh.material=highlightMaterial;
                }
                else if(mesh.tag=="hair")
                {
                    mesh.material = HairhighlightMaterial;
                }
            }
            else
            {
                if (mesh.tag=="body")
                {
                    mesh.material = originalMaterial;
                }
                else if(mesh.tag=="hair")
                {
                    mesh.material = HairoriginalMaterial;
                }
            }
        }
    }
}
