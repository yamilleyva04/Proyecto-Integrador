import socket
import threading

class NotificationSocketServer:
    def __init__(self, db_manager, host="127.0.0.1", port=6000):
        self.db = db_manager
        self.host = host
        self.port = port
        self.clients = []
        self.clients_lock = threading.Lock()  
        self.server_socket = None

    def iniciar(self):
        self.server_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.server_socket.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
        self.server_socket.bind((self.host, self.port))
        self.server_socket.listen(10)
        print(f"[SOCKET] Servidor TCP escuchando en {self.host}:{self.port}")

        hilo_aceptar = threading.Thread(target=self._aceptar_clientes, daemon=True)
        hilo_aceptar.start()

    def _aceptar_clientes(self):
        while True:
            client_sock, addr = self.server_socket.accept()
            with self.clients_lock:
                self.clients.append(client_sock)
            print(f"[SOCKET] Cliente conectado desde {addr}")
            hilo_cliente = threading.Thread(
                target=self._atender_cliente, args=(client_sock, addr), daemon=True
            )
            hilo_cliente.start()

    def _atender_cliente(self, client_sock, addr):
        try:
            with client_sock.makefile("r", encoding="utf-8") as reader:
                for linea in reader:
                    mensaje = linea.strip()
                    if not mensaje:
                        continue
                
                    registro = self.db.registrar_bitacora(mensaje)
                    print(f"[SOCKET] Evento: {registro}")
                    self.broadcast(registro)
        except Exception as e:
            print(f"[SOCKET] Error con {addr}: {e}")
        finally:
            with self.clients_lock:
                if client_sock in self.clients:
                    self.clients.remove(client_sock)
            client_sock.close()
            print(f"[SOCKET] Cliente desconectado: {addr}")

    def broadcast(self, mensaje):
        datos = (mensaje + "\n").encode("utf-8")
        with self.clients_lock:
            desconectados = []
            for cli in self.clients:
                try:
                    cli.sendall(datos)
                except Exception:
                    desconectados.append(cli)
            for cli in desconectados:
                self.clients.remove(cli)