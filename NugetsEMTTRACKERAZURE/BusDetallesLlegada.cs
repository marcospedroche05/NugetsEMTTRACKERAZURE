namespace NugetsEMTTRACKERAZURE
{
    public class BusDetallesLlegada
    {
        public string Linea { get; set; }
        public string ParadaNum { get; set; }
        public string Destino { get; set; }
        public int TiempoEstimado { get; set; }
        public int DistanciaBus { get; set; }
        public double? Latitud { get; set; }
        public double? Longitud { get; set; }

        public double? LatitudParada { get; set; }
        public double? LongitudParada { get; set; }
    }
}
