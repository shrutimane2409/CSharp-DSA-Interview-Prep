"""Executable SQLite reference examples using fictional order data."""
import sqlite3
import unittest

QUERIES = {
    "totals": """SELECT c.name, COALESCE(SUM(o.amount),0) AS total FROM customers c
                 LEFT JOIN orders o ON o.customer_id=c.id GROUP BY c.id,c.name ORDER BY c.id""",
    "never_ordered": """SELECT c.name FROM customers c WHERE NOT EXISTS
                         (SELECT 1 FROM orders o WHERE o.customer_id=c.id) ORDER BY c.id""",
    "ranking": """SELECT customer_id, amount, DENSE_RANK() OVER
                   (PARTITION BY customer_id ORDER BY amount DESC) AS r
                   FROM orders ORDER BY customer_id, r, id""",
    "above_average": """WITH avg_order AS (SELECT AVG(amount) AS avg_amount FROM orders)
                         SELECT id FROM orders, avg_order WHERE amount>avg_amount ORDER BY id""",
}
class SqlPractice(unittest.TestCase):
    def setUp(self):
        self.db = sqlite3.connect(":memory:")
        self.addCleanup(self.db.close)
        self.db.executescript("""
        CREATE TABLE customers(id INTEGER PRIMARY KEY, name TEXT NOT NULL);
        CREATE TABLE orders(id INTEGER PRIMARY KEY, customer_id INTEGER, amount INTEGER);
        INSERT INTO customers VALUES(1,'A'),(2,'B'),(3,'C');
        INSERT INTO orders VALUES(1,1,30),(2,1,30),(3,2,90);
        """)
    def test_totals(self):
        self.assertEqual(self.db.execute(QUERIES["totals"]).fetchall(), [("A",60),("B",90),("C",0)])
    def test_anti_join(self):
        self.assertEqual(self.db.execute(QUERIES["never_ordered"]).fetchall(), [("C",)])
    def test_ties(self):
        self.assertEqual(self.db.execute(QUERIES["ranking"]).fetchall(), [(1,30,1),(1,30,1),(2,90,1)])
    def test_cte(self):
        self.assertEqual(self.db.execute(QUERIES["above_average"]).fetchall(), [(3,)])
if __name__ == "__main__":
    unittest.main()
