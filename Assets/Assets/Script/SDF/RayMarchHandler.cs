using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.UI;

public class RayMarchHandler : MonoBehaviour
{
    public ComputeShader rayMarchCompute;
    RenderTexture outputTexture;
    public int textureSize = 64;
    public Camera renderCamera;
    private int CSMainKernel, JFA3DKernel;
    RenderTexture voxelTexture;
    [SerializeField] private int voxelResolution = 64;

    public GameObject sdfObject; // Assign your SDF object in the inspector
    public GameObject voxelizationObject; // Assign your voxelization object in the inspector

    private RenderTexture currentSeedTex;
    private RenderTexture nextSeedTex;

    public Light directionalLight;
    void Start()
    {
        CSMainKernel = rayMarchCompute.FindKernel("CSMain");
        JFA3DKernel = rayMarchCompute.FindKernel("JFA3D");
        InitRenderTexture();
          RunCSMain();
    }

    void InitRenderTexture()
    {
        outputTexture = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
        outputTexture.enableRandomWrite = true;
        outputTexture.Create();
    }

    void InitVoxelization()
    {
        voxelTexture = new RenderTexture(voxelResolution, voxelResolution, 0, RenderTextureFormat.RFloat);
        voxelTexture.volumeDepth = voxelResolution;
        voxelTexture.dimension = UnityEngine.Rendering.TextureDimension.Tex3D;
        voxelTexture.enableRandomWrite = true;
        voxelTexture.Create();
    }

    void RunCSMain()
    {
        
        rayMarchCompute.SetFloat("Time", Time.time);

        rayMarchCompute.SetFloats("ScreenSize", Screen.width, Screen.height);
        rayMarchCompute.SetVector("CameraPosition", renderCamera.transform.position);
        rayMarchCompute.SetMatrix("CameraToWorld", renderCamera.cameraToWorldMatrix);
        rayMarchCompute.SetMatrix("CameraInverseProjection", renderCamera.projectionMatrix.inverse);
        rayMarchCompute.SetVector("SpherePos", sdfObject.transform.position);
        rayMarchCompute.SetVector("lightDir", directionalLight.transform.forward * -1f);
        rayMarchCompute.SetVector("lightColor", directionalLight.color * directionalLight.intensity);
        rayMarchCompute.SetTexture(CSMainKernel, "Result", outputTexture);
        rayMarchCompute.Dispatch(CSMainKernel, Screen.width / 8, Screen.height / 8, 1);
    }

    void RunJFA3D()
    {
       
    }

    void InitJFA3D()
    {
        //currentSeedTex = MeshVoxelizer.VoxelizeMesh(voxelizationObject.GetComponent<MeshFilter>().sharedMesh, voxelizationObject.transform, voxelResolution);
        // currentSeedTex.dimension = UnityEngine.Rendering.TextureDimension.Tex3D;

        
    }


    void Update()
    {
        RunCSMain();
    }

    void OnGUI()
    {
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), outputTexture);
    }
}
