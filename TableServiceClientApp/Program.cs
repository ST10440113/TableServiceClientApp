using Azure;
using Azure.Data.Tables;
using Azure.Data.Tables.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace TableServiceClientApp
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            //Construct a new "TableServiceClient using a TableSharedKeyCredential.

            var serviceClient = new TableServiceClient(
                new Uri("https://st10440113.table.core.windows.net"),
                new TableSharedKeyCredential("st10440113", ""));


            // Create a new table. The TableItem class stores properties of the created table.
            TableItem table = serviceClient.CreateTableIfNotExists("NewTable");
            Console.WriteLine($"The created table's name is {table.Name}.");



            //// Use the <see cref="TableServiceClient"> to query the service. Passing in OData filter strings is optional.

            Pageable<TableItem> queryTableResults = serviceClient.Query(filter: $"TableName eq 'NewTable'");

            Console.WriteLine("The following are the names of the tables in the query results:");

            // Iterate the <see cref="Pageable"> in order to access queried tables.

            foreach (TableItem Table in queryTableResults)
            {
                Console.WriteLine(Table.Name);
            }

            //Deletes the table made previously.
            serviceClient.DeleteTable("NewTable");

            // Construct a new <see cref="TableClient" /> using a <see cref="TableSharedKeyCredential" />.
            var tableClient = new TableClient(
                new Uri("https://st10440113.table.core.windows.net"),
                "TableMucho",
                new TableSharedKeyCredential("st10440113", ""));

            // Create the table in the service.
            tableClient.Create();

            // Make a dictionary entity by defining a <see cref="TableEntity">.
            var tableEntity = new TableEntity("Table", "4")
 {
    { "Product", "Marker Set" },
    { "Price", 5.00 },
    { "Quantity", 21 }
};

            Console.WriteLine($"{tableEntity.RowKey}: {tableEntity["Product"]} costs ${tableEntity.GetDouble("Price")}.");

           // Add the newly created entity.
            tableClient.AddEntity(tableEntity);

            Pageable<TableEntity> queryResultsFilter = tableClient.Query<TableEntity>(filter: $"PartitionKey eq 'Table'");

            // Iterate the <see cref="Pageable"> to access all queried entities.
            foreach (TableEntity qEntity in queryResultsFilter)
            {
               Console.WriteLine($"{qEntity.GetString("Product")}: {qEntity.GetDouble("Price")}");
            }

            Console.WriteLine($"The query returned {queryResultsFilter.Count()} entities.");

            // Delete the entity given the partition and row key.
            tableClient.DeleteEntity("Table", "4");

            // Construct a new TableClient using a connection string.

            var client = new TableClient(
                "",
               "TableStringtwo");

            // Create the table if it doesn't already exist.

            client.CreateIfNotExists();

            // Now attempt to create the same table unconditionally.

            try
            {
                client.Create();
            }
            catch (RequestFailedException ex) when (ex.Status == (int)HttpStatusCode.Conflict)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
