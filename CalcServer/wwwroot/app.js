const form = document.getElementById("calcForm");
const leftInput = document.getElementById("left");
const rightInput = document.getElementById("right");
const operationSelect = document.getElementById("operation");
const resultValue = document.getElementById("resultValue");
const resultFormula = document.getElementById("resultFormula");
const requestPreview = document.getElementById("requestPreview");
const operationsList = document.getElementById("operationsList");
const healthBadge = document.getElementById("healthBadge");

const operationLabels = {
  add: { title: "Додавання", sign: "+" },
  subtract: { title: "Віднімання", sign: "-" },
  multiply: { title: "Множення", sign: "*" },
  divide: { title: "Ділення", sign: "/" },
  power: { title: "Піднесення до степеня", sign: "^" }
};

function buildPayload() {
  return {
    Operation: operationSelect.value,
    Left: Number(leftInput.value),
    Right: Number(rightInput.value)
  };
}

function renderPreview() {
  if (!requestPreview) {
    return;
  }

  requestPreview.textContent = JSON.stringify(buildPayload(), null, 2);
}

function renderOperations(operations) {
  if (!operationsList) {
    return;
  }

  operationsList.innerHTML = "";
  operations.forEach((operation) => {
    const meta = operationLabels[operation] ?? { title: operation, sign: "?" };
    const pill = document.createElement("div");
    pill.className = "operation-pill";
    pill.innerHTML = `<span>${meta.title}</span><code>${operation}</code>`;
    operationsList.appendChild(pill);
  });
}

function updateResult(payload, result) {
  const sign = operationLabels[payload.Operation]?.sign ?? "?";
  if (resultValue) {
    resultValue.textContent = String(result.Result);
  }

  if (resultFormula) {
    resultFormula.textContent = `${payload.Left} ${sign} ${payload.Right} = ${result.Result}`;
  }
}

async function checkHealth() {
  if (!healthBadge) {
    return;
  }

  try {
    const response = await fetch("/health");
    if (!response.ok) {
      throw new Error("Health endpoint returned an error.");
    }

    healthBadge.textContent = "Сервіс активний";
    healthBadge.className = "status-badge ok";
  } catch {
    healthBadge.textContent = "Сервіс недоступний";
    healthBadge.className = "status-badge error";
  }
}

async function loadOperations() {
  const response = await fetch("/api/operations");
  const operations = await response.json();
  renderOperations(operations);
}

if (form && leftInput && rightInput && operationSelect) {
  form.addEventListener("submit", async (event) => {
    event.preventDefault();

    const payload = buildPayload();
    renderPreview();

    try {
      const response = await fetch("/api/calculate", {
        method: "POST",
        headers: {
          "Content-Type": "application/json"
        },
        body: JSON.stringify(payload)
      });

      const data = await response.json();
      if (!response.ok) {
        if (resultValue) {
          resultValue.textContent = "Error";
        }

        if (resultFormula) {
          resultFormula.textContent = data.error ?? "Невідома помилка.";
        }

        return;
      }

      updateResult(payload, data);
    } catch (error) {
      if (resultValue) {
        resultValue.textContent = "Error";
      }

      if (resultFormula) {
        resultFormula.textContent = "Не вдалося звернутися до сервісу.";
      }

      console.error(error);
    }
  });

  [leftInput, rightInput, operationSelect].forEach((element) => {
    element.addEventListener("input", renderPreview);
    element.addEventListener("change", renderPreview);
  });
}

renderPreview();
checkHealth();
loadOperations().catch((error) => console.error(error));
