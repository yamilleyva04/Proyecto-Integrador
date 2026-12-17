import os
import sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from flask import Flask, request, jsonify
import pyodbc
from dbpython import DatabaseManager
from mi_socket import NotificationSocketServer

app = Flask(__name__)
db = DatabaseManager(server=r"localhost\SQLEXPRESS", database="EscuelaPrimaria")
socket_srv = NotificationSocketServer(db)


@app.errorhandler(pyodbc.Error)
def manejar_error_sql(e):
    return jsonify({"error": f"Error de SQL Server: {str(e)}"}), 400


@app.route("/api/login", methods=["POST"])
def login():
    d = request.json
    user = db.validar_login(d.get("usuario", ""), d.get("password", ""))
    if user:
        return jsonify({"ok": True, "usuario": user["usuario"], "rol": user["rol"]}), 200
    return jsonify({"ok": False, "mensaje": "Usuario o contraseña incorrectos"}), 401


@app.route("/api/alumnos", methods=["GET"])
def get_alumnos():
    return jsonify(db.listar("SELECT id, nombre, apellido, matricula, grado FROM dbo.alumnos"))

@app.route("/api/alumnos", methods=["POST"])
def add_alumno():
    d = request.json
    grado = d.get("grado") or None
    nuevo_id = db.insertar(
        "INSERT INTO dbo.alumnos (nombre, apellido, matricula, grado) VALUES (?, ?, ?, ?)",
        (d["nombre"], d["apellido"], d["matricula"], grado)
    )
    return jsonify({"id": nuevo_id}), 201

@app.route("/api/alumnos/<int:id>", methods=["PUT"])
def update_alumno(id):
    d = request.json
    grado = d.get("grado") or None
    db.ejecutar(
        "UPDATE dbo.alumnos SET nombre=?, apellido=?, matricula=?, grado=? WHERE id=?",
        (d["nombre"], d["apellido"], d["matricula"], grado, id)
    )
    return jsonify({"actualizado": True})

@app.route("/api/alumnos/<int:id>", methods=["DELETE"])
def delete_alumno(id):
    db.ejecutar("DELETE FROM dbo.alumnos WHERE id=?", (id,))
    return jsonify({"eliminado": True})


@app.route("/api/profesores", methods=["GET"])
def get_profesores():
    return jsonify(db.listar("SELECT id, nombre, apellido, num_empleado, especialidad FROM dbo.profesores"))

@app.route("/api/profesores", methods=["POST"])
def add_profesor():
    d = request.json
    esp = d.get("especialidad") or None
    nuevo_id = db.insertar(
        "INSERT INTO dbo.profesores (nombre, apellido, num_empleado, especialidad) VALUES (?, ?, ?, ?)",
        (d["nombre"], d["apellido"], d["num_empleado"], esp)
    )
    return jsonify({"id": nuevo_id}), 201

@app.route("/api/profesores/<int:id>", methods=["PUT"])
def update_profesor(id):
    d = request.json
    esp = d.get("especialidad") or None
    db.ejecutar(
        "UPDATE dbo.profesores SET nombre=?, apellido=?, num_empleado=?, especialidad=? WHERE id=?",
        (d["nombre"], d["apellido"], d["num_empleado"], esp, id)
    )
    return jsonify({"actualizado": True})

@app.route("/api/profesores/<int:id>", methods=["DELETE"])
def delete_profesor(id):
    db.ejecutar("DELETE FROM dbo.profesores WHERE id=?", (id,))
    return jsonify({"eliminado": True})


@app.route("/api/materias", methods=["GET"])
def get_materias():
    return jsonify(db.listar("SELECT id, nombre, creditos FROM dbo.materias"))

@app.route("/api/materias", methods=["POST"])
def add_materia():
    d = request.json
    nuevo_id = db.insertar(
        "INSERT INTO dbo.materias (nombre, creditos) VALUES (?, ?)",
        (d["nombre"], int(d["creditos"]))
    )
    return jsonify({"id": nuevo_id}), 201

@app.route("/api/materias/<int:id>", methods=["PUT"])
def update_materia(id):
    d = request.json
    db.ejecutar(
        "UPDATE dbo.materias SET nombre=?, creditos=? WHERE id=?",
        (d["nombre"], int(d["creditos"]), id)
    )
    return jsonify({"actualizado": True})

@app.route("/api/materias/<int:id>", methods=["DELETE"])
def delete_materia(id):
    db.ejecutar("DELETE FROM dbo.materias WHERE id=?", (id,))
    return jsonify({"eliminado": True})



@app.route("/api/aulas", methods=["GET"])
def get_aulas():
    return jsonify(db.listar("SELECT id, edificio, capacidad FROM dbo.aulas"))

@app.route("/api/aulas", methods=["POST"])
def add_aula():
    d = request.json
    nuevo_id = db.insertar(
        "INSERT INTO dbo.aulas (edificio, capacidad) VALUES (?, ?)",
        (d["edificio"], int(d["capacidad"]))
    )
    return jsonify({"id": nuevo_id}), 201

@app.route("/api/aulas/<int:id>", methods=["PUT"])
def update_aula(id):
    d = request.json
    db.ejecutar(
        "UPDATE dbo.aulas SET edificio=?, capacidad=? WHERE id=?",
        (d["edificio"], int(d["capacidad"]), id)
    )
    return jsonify({"actualizado": True})

@app.route("/api/aulas/<int:id>", methods=["DELETE"])
def delete_aula(id):
    db.ejecutar("DELETE FROM dbo.aulas WHERE id=?", (id,))
    return jsonify({"eliminado": True})



@app.route("/api/grupos", methods=["GET"])
def get_grupos():
    return jsonify(db.listar("SELECT id, nombre_grupo, id_profesor, id_materia, id_aula FROM dbo.grupos"))

@app.route("/api/grupos", methods=["POST"])
def add_grupo():
    d = request.json
    id_prof = d.get("id_profesor") or None
    id_mat = d.get("id_materia") or None
    id_aula = d.get("id_aula") or None
    nuevo_id = db.insertar(
        "INSERT INTO dbo.grupos (nombre_grupo, id_profesor, id_materia, id_aula) VALUES (?, ?, ?, ?)",
        (d["nombre_grupo"], id_prof, id_mat, id_aula)
    )
    return jsonify({"id": nuevo_id}), 201

@app.route("/api/grupos/<int:id>", methods=["PUT"])
def update_grupo(id):
    d = request.json
    id_prof = d.get("id_profesor") or None
    id_mat = d.get("id_materia") or None
    id_aula = d.get("id_aula") or None
    db.ejecutar(
        "UPDATE dbo.grupos SET nombre_grupo=?, id_profesor=?, id_materia=?, id_aula=? WHERE id=?",
        (d["nombre_grupo"], id_prof, id_mat, id_aula, id)
    )
    return jsonify({"actualizado": True})

@app.route("/api/grupos/<int:id>", methods=["DELETE"])
def delete_grupo(id):
    db.ejecutar("DELETE FROM dbo.grupos WHERE id=?", (id,))
    return jsonify({"eliminado": True})


if __name__ == "__main__":
    socket_srv.iniciar()
    print(f"[BD] Conectado a SQL Server ({db.driver}) -> {db.server} / {db.database}")
    print("[API REST] Iniciando Web Service en http://127.0.0.1:5000")
    app.run(host="127.0.0.1", port=5000, debug=False, use_reloader=False)