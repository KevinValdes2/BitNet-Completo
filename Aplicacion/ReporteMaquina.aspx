<!DOCTYPE html>
<html lang="es">
<head>
  <meta charset="UTF-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
  <title>Reporte de Máquina</title>
  <!-- Bootstrap 5 (CDN) -->
  <link
    href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css"
    rel="stylesheet"
  />

  <!-- Estilos adicionales (Opcional) -->
  <style>
    /* Ajusta márgenes, fuentes, etc. según tus preferencias */
    body {
      background-color: #f8f9fa;
    }
    .card {
      margin-bottom: 1rem;
    }
    .card-header {
      font-weight: bold;
    }
  </style>
</head>

<body>
  <!-- Encabezado / Barra de filtros -->
  <div class="container-fluid bg-white py-3 mb-4">
    <div class="row align-items-center">
      <div class="col-md-6">
        <h1 class="h3 mb-0">Reporte de Máquina</h1>
      </div>
      <div class="col-md-6 text-md-end mt-3 mt-md-0">
        <!-- Filtros: Fecha, Turno, Línea, etc. -->
        <label for="fecha" class="me-2">Fecha:</label>
        <input type="date" id="fecha" name="fecha" class="me-3" />

        <label for="turno" class="me-2">Turno:</label>
        <select id="turno" name="turno" class="me-3">
          <option value="1">1</option>
          <option value="2">2</option>
          <option value="3">3</option>
        </select>

        <label for="linea" class="me-2">Línea:</label>
        <select id="linea" name="linea" class="me-3">
          <option value="LH">LH</option>
          <option value="RH">RH</option>
        </select>

        <button class="btn btn-primary">Filtrar</button>
      </div>
    </div>
  </div>

  <!-- Contenedor principal -->
  <div class="container-fluid">
    <div class="row">
      <!-- Sección Tabla -->
      <div class="col-lg-4">
        <div class="card">
          <div class="card-header">Datos</div>
          <div class="card-body table-responsive">
            <table class="table table-striped table-hover">
              <thead>
                <tr>
                  <th>Hora</th>
                  <th>Real LH</th>
                  <th>Real RH</th>
                  <th>Meta</th>
                </tr>
              </thead>
              <tbody>
                <!-- Ejemplo de filas; ajusta según tu data -->
                <tr>
                  <td>8:00</td>
                  <td>10</td>
                  <td>12</td>
                  <td>15</td>
                </tr>
                <tr>
                  <td>9:00</td>
                  <td>8</td>
                  <td>14</td>
                  <td>15</td>
                </tr>
                <tr>
                  <td>10:00</td>
                  <td>12</td>
                  <td>10</td>
                  <td>15</td>
                </tr>
                <!-- Agrega más filas según sea necesario -->
              </tbody>
            </table>
          </div>
        </div>
      </div>

      <!-- Sección Gráfica -->
      <div class="col-lg-8">
        <div class="card">
          <div class="card-header">Gráfica de Producción</div>
          <div class="card-body">
            <canvas id="myChart" width="400" height="200"></canvas>
          </div>
        </div>
      </div>
    </div>

    <!-- Sección de KPI Cards (LH, RH, etc.) -->
    <div class="row my-4">
      <!-- KPI LH -->
      <div class="col-md-3">
        <div class="card text-center">
          <div class="card-header">LH</div>
          <div class="card-body">
            <p>Performance: <span id="lh-performance">0%</span></p>
            <p>Calidad: <span id="lh-calidad">0%</span></p>
            <p>Disponibilidad: <span id="lh-disponibilidad">10%</span></p>
            <p>OEE: <span id="lh-oee">0%</span></p>
          </div>
        </div>
      </div>
      <!-- KPI RH -->
      <div class="col-md-3">
        <div class="card text-center">
          <div class="card-header">RH</div>
          <div class="card-body">
            <p>Performance: <span id="rh-performance">0%</span></p>
            <p>Calidad: <span id="rh-calidad">10%</span></p>
            <p>Disponibilidad: <span id="rh-disponibilidad">10%</span></p>
            <p>OEE: <span id="rh-oee">0%</span></p>
          </div>
        </div>
      </div>
      <!-- KPI Extra 1 (Ejemplo) -->
      <div class="col-md-3">
        <div class="card text-center">
          <div class="card-header">Total partes</div>
          <div class="card-body">
            <h4 id="total-partes">0</h4>
          </div>
        </div>
      </div>
      <!-- KPI Extra 2 (Ejemplo) -->
      <div class="col-md-3">
        <div class="card text-center">
          <div class="card-header">Tiempo muerto</div>
          <div class="card-body">
            <!-- Puedes reemplazar la imagen por un ícono o texto -->
            <img src="https://via.placeholder.com/100x100?text=N/A" alt="Tiempo muerto" class="img-fluid" />
          </div>
        </div>
      </div>
    </div>
  </div>

  <!-- Scripts de librerías (al final para optimizar carga) -->
  <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
  <script src="https://cdn.jsdelivr.net/npm/chart.js@4.2.1/dist/chart.umd.min.js"></script>

  <!-- Script para inicializar la gráfica -->
  <script>
    // Ejemplo de datos para la gráfica
    // Ajusta según la información real que manejes
    const labels = [
      '8:00', '9:00', '10:00', '11:00', '12:00', '13:00', '14:00'
    ];
    const data = {
      labels: labels,
      datasets: [
        {
          label: 'Real LH',
          data: [10, 8, 12, 14, 9, 11, 15],
          borderColor: 'rgba(54, 162, 235, 1)',
          backgroundColor: 'rgba(54, 162, 235, 0.2)',
          tension: 0.1
        },
        {
          label: 'Real RH',
          data: [12, 14, 10, 13, 16, 9, 14],
          borderColor: 'rgba(255, 99, 132, 1)',
          backgroundColor: 'rgba(255, 99, 132, 0.2)',
          tension: 0.1
        },
        {
          label: 'Meta',
          data: [15, 15, 15, 15, 15, 15, 15],
          borderColor: 'rgba(75, 192, 192, 1)',
          backgroundColor: 'rgba(75, 192, 192, 0.2)',
          tension: 0.1
        }
      ]
    };

    // Configuración de la gráfica
    const config = {
      type: 'line',
      data: data,
      options: {
        responsive: true,
        maintainAspectRatio: false,
        scales: {
          y: {
            beginAtZero: true
          }
        }
      }
    };

    // Renderizar la gráfica
    window.addEventListener('load', () => {
      const ctx = document.getElementById('myChart').getContext('2d');
      new Chart(ctx, config);
    });
  </script>
</body>
</html>
