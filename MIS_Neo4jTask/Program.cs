
using MIS_Neo4jTask.DataAccess;
using System;

namespace MIS_Neo4jTask
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            await using Neo4jDataAccess db =
                new Neo4jDataAccess();

            try
            {
                // Connect to Neo4j
                await db.ConnectAsync();

                // Q1 - Create Graph
                await db.CreateGraph();

                // Q2 - Delete Nodes,
                // Relationships and Properties
                await db.DeleteGraphElements();

                // Q3 - Update Properties
                await db.UpdateGraph();

                // Q4 - Find Nodes
                await db.FindNodes();

                // Q5 - Find Relationships
                await db.FindRelationships();

                // Show Final Data
                await db.ShowFinalData();

                Console.WriteLine(
                    "\nAll Neo4j Tasks Completed Successfully!"
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "\nError: " + ex.Message
                );
            }
        }
    }
}
