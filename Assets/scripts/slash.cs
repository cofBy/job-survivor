using System.Collections;
using UnityEngine;

public class slash : MonoBehaviour
{
    [Header("visuals")]
    public Material slashMaterial;
    public MeshRenderer renderer;
    public float slashTime;
    public float fadeTime;
    float fade;
    float timer;

    IEnumerator Start()
    {
        Material newMat = new Material(slashMaterial);

        renderer.material = newMat;

        timer = slashTime;
        while (timer > 0.0f)
        {
            timer -= Time.deltaTime;
            fade = timer / slashTime;

            newMat.SetFloat("_deep", fade);

            yield return null;
        }
        newMat.SetFloat("_deep", 0.0f);

        timer = 0.0f;
        while (timer > -fadeTime)
        {
            timer -= Time.deltaTime;
            fade = timer / fadeTime;

            newMat.SetFloat("_deep", fade);

            yield return null;
        }
        newMat.SetFloat("_deep", -1.0f);

        Destroy(gameObject);
    }
}
