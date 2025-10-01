const modificaForm = document.getElementById('modificaProiezioneForm');
const modificaBtn = document.getElementById('modificaBtn');
const proiezioneIdInput = document.getElementById('proiezioneId');

async function caricaProiezione(id) {
    try {
        const response = await fetch(`http://localhost:5081/api/proiezioni/${id}`);
        if (response.ok) {
            const proiezione = await response.json();
            popolaForm(proiezione);
        }
    } catch (error) {
        console.error('Errore:', error);
    }
}

function popolaForm(proiezione) {
    console.log("Popolo il form con:", proiezione);
    document.getElementById('titolo').value = proiezione.titolo;
    document.getElementById('durata').value = proiezione.durata;
    document.getElementById('genere').value = proiezione.genere;
    document.getElementById('nazionalita').value = proiezione.nazionalita;
    document.getElementById('lingua').value = proiezione.lingua;
    document.getElementById('descrizione').value = proiezione.descrizione;
    document.getElementById('sala').value = proiezione.sala;
    document.getElementById('orario').value = proiezione.dataOraProiezione;
    document.getElementById('locandina').value = proiezione.locandina;
    proiezioneIdInput.value = proiezione.id;
}

modificaBtn.addEventListener('click', async function(e) {
    e.preventDefault();
    
    try {
        const proiezioneId = proiezioneIdInput.value;
        const proiezione = {
            id: parseInt(proiezioneId),
            titolo: document.getElementById('titolo').value,
            durata: parseInt(document.getElementById('durata').value),
            genere: document.getElementById('genere').value,
            nazionalita: document.getElementById('nazionalita').value,
            lingua: document.getElementById('lingua').value,
            descrizione: document.getElementById('descrizione').value,
            sala: document.getElementById('sala').value,
            dataOraProiezione: new Date(document.getElementById('orario').value).toISOString(),
            locandina: document.getElementById('locandina').value
        };

        const response = await fetch(`http://localhost:5081/api/proiezioni/${proiezioneId}`, {
            method: 'PATCH',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(proiezione)
        });
        
        if (response.ok) {
            window.location.href = '../proiezioni/proiezioni.html';
        }
    } catch (error) {
        console.error('Errore:', error);
    }
});

document.addEventListener('DOMContentLoaded', function() {
    const urlParams = new URLSearchParams(window.location.search);
    const id = urlParams.get('id');
    caricaProiezione(id);
});