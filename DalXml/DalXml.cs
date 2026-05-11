using DalApi;

namespace DalXml
{
    // internal sealed singleton to match Factory expectations (AssemblyName = "DalXml", typeName = "DalXml.DalXml")
    internal sealed class DalXml : IDal
    {
        private static readonly DalImplementation.ProductXml s_product = new DalImplementation.ProductXml();
        private static readonly DalImplementation.CustomerXml s_customer = new DalImplementation.CustomerXml();
        private static readonly DalImplementation.SaleXml s_sale = new DalImplementation.SaleXml();

        // Instance property is required by DalApi.Factory via reflection
        internal static IDal Instance { get; } = new DalXml();

        // private ctor to enforce singleton
        private DalXml() { }

        public IProduct Product => s_product;
        public ICustomer Customer => s_customer;
        public ISale Sale => s_sale;
    }
}
