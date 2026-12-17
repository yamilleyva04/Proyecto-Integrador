import pyodbc
import threading
from datetime import date, datetime


class DatabaseManager:
    def __init__(self, server=r"localhost\SQLEXPRESS", database="EscuelaPrimaria"):
        self.server = server
        self.database = database
        self.driver = self._detectar_driver()
        self._lock = threading.Lock()

    def _detectar_driver(self):
        preferidos = [
            "ODBC Driver 18 for SQL Server",
            "ODBC Driver 17 for SQL Server",
            "SQL Server"
        ]
        instalados = pyodbc.drivers()
        for drv in preferidos:
            if drv in instalados:
                return drv
        raise RuntimeError(f"No se encontró driver ODBC para SQL Server. Instalados: {instalados}")

    def _conectar(self):
        conn_str = (
            f"DRIVER={{{self.driver}}};"
            f"SERVER={self.server};"
            f"DATABASE={self.database};"
            f"Trusted_Connection=yes;"
            f"TrustServerCertificate=yes;"
        )
        return pyodbc.connect(conn_str)

    def _fila_a_dict(self, cursor, row):
        resultado = {}
        for col, val in zip(cursor.description, row):
            if isinstance(val, (date, datetime)):
                resultado[col[0]] = val.strftime("%Y-%m-%d")
            elif isinstance(val, str):
                resultado[col[0]] = val.strip()
            else:
                resultado[col[0]] = val
        return resultado

    def validar_login(self, usuario, password):
        with self._lock:
            with self._conectar() as conn:
                cur = conn.cursor()
                cur.execute(
                    "SELECT id_usuario, usuario, rol FROM dbo.usuarios WHERE usuario=? AND password=?",
                    (usuario, password)
                )
                row = cur.fetchone()
                return self._fila_a_dict(cur, row) if row else None

    def registrar_bitacora(self, mensaje):
        with self._lock:
            with self._conectar() as conn:
                cur = conn.cursor()
                ahora = datetime.now()
                cur.execute(
                    "INSERT INTO dbo.bitacora (fecha, mensaje) VALUES (?, ?)",
                    (ahora, mensaje[:300])
                )
                conn.commit()
                return f"[{ahora.strftime('%Y-%m-%d %H:%M:%S')}] {mensaje}"

    def listar(self, query, params=()):
        with self._lock:
            with self._conectar() as conn:
                cur = conn.cursor()
                cur.execute(query, params)
                return [self._fila_a_dict(cur, r) for r in cur.fetchall()]

    def insertar(self, query, params=()):
        with self._lock:
            with self._conectar() as conn:
                cur = conn.cursor()
                cur.execute(query, params)
                cur.execute("SELECT CAST(SCOPE_IDENTITY() AS INT)")
                nuevo_id = cur.fetchone()[0]
                conn.commit()
                return nuevo_id

    def ejecutar(self, query, params=()):
        with self._lock:
            with self._conectar() as conn:
                cur = conn.cursor()
                cur.execute(query, params)
                conn.commit()
                return cur.rowcount