using UnityEngine;

public class DayCycle : MonoBehaviour
{
    [SerializeField]
    GameObject planet;
    [SerializeField]
    GameObject atmosphere;
    [SerializeField]
    GameObject cloudsLow;
    [SerializeField]
    GameObject cloudsHigh;
    Material planetMaterial;
    Material atmosphereMaterial;
    Material cloudsLowMaterial;
    Material cloudsHighMaterial;
    [SerializeField]
    float speedPlanet=0.1f;
    [SerializeField]
    float speedAtmosphere = 0.1f;
    [SerializeField]
    float speedCloudsL = 0.1f;
    [SerializeField]
    float speedCloudsH = 0.1f;
    float timePassed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        planetMaterial = planet.GetComponent<Renderer>().material;
        atmosphereMaterial = atmosphere.GetComponent<Renderer>().material;
        cloudsLowMaterial = cloudsLow.GetComponent<Renderer>().material;
        cloudsHighMaterial = cloudsHigh.GetComponent<Renderer>().material;
        timePassed = 0;
    }

    // Update is called once per frame
    void Update()
    {
        timePassed += Time.deltaTime;
        planetMaterial.SetFloat("_Rotation", timePassed * speedPlanet);
        atmosphereMaterial.SetFloat("_Rotation", timePassed * speedAtmosphere);
        cloudsLowMaterial.SetFloat("_Rotation", timePassed * speedCloudsL);
        cloudsHighMaterial.SetFloat("_Rotation", timePassed * speedCloudsH);

    }
}
