namespace NugetsEMTTRACKERAZURE
{
    public class EstacionCercanias
    {
        [CsvHelper.Configuration.Attributes.Name("CÓDIGO")]
        public string Codigo { get; set; }
        [CsvHelper.Configuration.Attributes.Name("DESCRIPCION")]
        public string Nombre { get; set; }
        [CsvHelper.Configuration.Attributes.Name("LATITUD")]
        public double Latitud { get; set; }
        [CsvHelper.Configuration.Attributes.Name("LONGITUD")]
        public double Longitud { get; set; }
        [CsvHelper.Configuration.Attributes.Name("DIRECCIÓN")]
        public string Direccion { get; set; }
    }
}
