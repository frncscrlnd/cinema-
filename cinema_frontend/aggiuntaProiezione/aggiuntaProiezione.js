const form = document.getElementById('proiezioneForm');
const submitBtn = document.getElementById('submitBtn');
form.addEventListener('submit', async function(e) {
     e.preventDefault();
    try {
            const proiezione = {
                titolo: document.getElementById('titolo').value,
                durata: parseInt(document.getElementById('durata').value),
                genere: document.getElementById('genere').value,
                lingua: document.getElementById('lingua').value,
                nazionalita: document.getElementById('nazionalita').value,
                descrizione: document.getElementById('descrizione').value,
                sala: document.getElementById('sala').value,
                dataOraProiezione: new Date(document.getElementById('orario').value).toISOString(),
                locandina: document.getElementById('locandina').value
            };
        
        const response = await fetch("http://localhost:5081/api/proiezioni", {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(proiezione)
        });
        
        if (response.ok) {
            const data = await response.json();
            form.reset();
        } 
    }catch (error) {
        console.error('Errore:', error);
    }
});