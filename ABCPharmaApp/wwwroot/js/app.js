//variables
const API_URL = "https://localhost:7050";
var medicines = [];

//functions
async function loadMedicines() {
    var response = await fetch(`${API_URL}/api/medicines`);
   
    if (response.ok) {
        medicines = await response.json();
        loadGrid(medicines);
    };
}

async function loadGrid(medicines) {

    const grid = document.getElementById('medicineGrid');
    grid.innerHTML = "";

    medicines.forEach(m => {
        let row = document.createElement('tr');

        let expiry = new Date(m.expiryDate.split("T")[0]); // "2026-07-15"
        let today = new Date();
        let daysToExpiry = Math.floor((expiry - today) / (1000 * 60 * 60 * 24));
        
        row.innerHTML = `
            <td>${m.fullName}</td>
            <td>${m.expiryDate}</td>
            <td>${m.quantity}</td>
            <td>${m.price.toFixed(2)}</td>
            <td>${m.brand}</td>
        `;
        grid.appendChild(row);

        if (daysToExpiry < 30) {
            row.classList.add("table-danger");
        } else if (m.quantity < 10) {
            row.classList.add("table-warning");
        }
    });
}

document.getElementById("searchBox").addEventListener("keydown", function (event) {
    if (event.key === "Enter") {
        event.preventDefault();
        const query = this.value.toLowerCase();
        const filtered = medicines.filter(m => m.fullName.toLowerCase().includes(query));
        loadGrid(filtered);
    }
});

document.getElementById('addMedicineForm').addEventListener('submit', async (e) => {
    e.preventDefault();

    const medicine = {
        fullName: document.getElementById('fullName').value,
        notes: document.getElementById('notes').value,
        expiryDate: document.getElementById('expiryDate').value,
        quantity: parseInt(document.getElementById('quantity').value),
        price: parseFloat(document.getElementById('price').value),
        brand: document.getElementById('brand').value
    };

 var response= await fetch(`${API_URL}/api/medicines` , {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(medicine)
    });

    if (response.ok) {
        
        document.getElementById("addMedicineForm").reset();
        loadMedicines();
    } else {
        alert("Error adding medicine");
    }
});

document.addEventListener("DOMContentLoaded", loadMedicines);
