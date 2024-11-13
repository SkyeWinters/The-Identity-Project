using UnityEngine;
using UnityEditor;
using System.IO;

public class NormalInverter : MonoBehaviour
{
    [MenuItem("Tools/Invert Normals")]
    static void InvertSelectedMeshNormals()
    {
        // Get the selected object in the Editor
        GameObject selectedObject = Selection.activeGameObject;
        
        // Ensure there's a valid selection and a MeshFilter component
        if (selectedObject == null || selectedObject.GetComponent<MeshFilter>() == null)
        {
            Debug.LogError("Please select an object with a MeshFilter component.");
            return;
        }

        // Get the mesh to invert
        Mesh originalMesh = selectedObject.GetComponent<MeshFilter>().sharedMesh;
        if (originalMesh == null)
        {
            Debug.LogError("The selected object has no mesh.");
            return;
        }

        // Create a new mesh to store the inverted normals
        Mesh invertedMesh = Instantiate(originalMesh);
        Vector3[] normals = invertedMesh.normals;

        // Invert the normals
        for (int i = 0; i < normals.Length; i++)
        {
            normals[i] = -normals[i];
        }
        invertedMesh.normals = normals;

        // Reverse the triangle winding order for correct rendering
        for (int i = 0; i < invertedMesh.subMeshCount; i++)
        {
            int[] triangles = invertedMesh.GetTriangles(i);
            for (int j = 0; j < triangles.Length; j += 3)
            {
                // Swap the first and third vertices to invert the winding order
                int temp = triangles[j];
                triangles[j] = triangles[j + 2];
                triangles[j + 2] = temp;
            }
            invertedMesh.SetTriangles(triangles, i);
        }

        // Create the output directory if it doesn’t exist
        string folderPath = "Assets/Inversions";
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            AssetDatabase.CreateFolder("Assets", "Inversions");
        }

        // Save the inverted mesh as a new asset
        string assetPath = Path.Combine(folderPath, $"{selectedObject.name}_Inverted.asset");
        AssetDatabase.CreateAsset(invertedMesh, assetPath);
        AssetDatabase.SaveAssets();

        Debug.Log($"Inverted mesh saved to: {assetPath}");
    }
}
