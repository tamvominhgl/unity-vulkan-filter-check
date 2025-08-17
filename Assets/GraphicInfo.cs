using System.Text;
using TMPro;
using UnityEngine;

public class GraphicInfo : MonoBehaviour
{
    [SerializeField] TMP_Text m_graphicsTMP;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var builder = new StringBuilder(512);
        builder.Append("GPU: ").Append(SystemInfo.graphicsDeviceName);
        builder.Append("\nGPU: ").Append(SystemInfo.graphicsDeviceVersion);
        builder.Append(" [").Append(SystemInfo.graphicsDeviceType).Append("]");
        m_graphicsTMP.SetText(builder);
    }
}
