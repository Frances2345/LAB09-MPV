using UnityEngine;

public class CalculadorRebote : MonoBehaviour
{
    public float distanciaMaxima = 10f;

    public LayerMask capaColision = -1;

    private void OnDrawGizmos()
    {
        Vector3 origen = transform.position;
        Vector3 direccionIncidencia = transform.forward;

        Gizmos.color = Color.yellow;
        RaycastHit hit;

        if (Physics.Raycast(origen, direccionIncidencia, out hit, distanciaMaxima, capaColision))
        {
            Vector3 puntoImpacto = hit.point;
            Vector3 vectorNormal = hit.normal;

            float productoEscalar = Vector3.Dot(direccionIncidencia, vectorNormal);
            Vector3 direccionRebote = direccionIncidencia - 2 * productoEscalar * vectorNormal;

            Gizmos.color = Color.red;
            Gizmos.DrawLine(origen, puntoImpacto);
            Gizmos.DrawSphere(puntoImpacto, 0.1f);

            Gizmos.color = Color.blue;
            Gizmos.DrawLine(puntoImpacto, puntoImpacto + vectorNormal * 1.5f);

            Gizmos.color = Color.green;
            Gizmos.DrawLine(puntoImpacto, puntoImpacto + direccionRebote * 3f);
        }
        else
        {
            Gizmos.DrawLine(origen, origen + direccionIncidencia * distanciaMaxima);
        }
    }
}