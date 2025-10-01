let postiOccupati = [];
let postoSelezionato = null;
let proiezioneId = null;
let proiezioneData = null;

document.addEventListener('DOMContentLoaded', async function() {
    const urlParams = new URLSearchParams(window.location.search);
    proiezioneId = urlParams.get('proiezioneId');

    await caricaDatiProiezione();
    await caricaPostiOccupati();
    
    generaMappaPosti();
    
    document.getElementById('conferma-acquisto').addEventListener('click', confermaAcquisto);
});

async function caricaDatiProiezione() {
    try {
        const response = await fetch(`http://localhost:5081/api/proiezioni/${proiezioneId}`);
        if (response.ok) {
            proiezioneData = await response.json();
            mostraInfoProiezione();
        }
    } catch (error) {
        console.error('Errore: ', error);
    }
}

function mostraInfoProiezione() {
    if (!proiezioneData) return;
    
    const dataOra = new Date(proiezioneData.dataOraProiezione).toLocaleString('it-IT');
    
    document.getElementById('locandina').src = proiezioneData.locandina;
    document.getElementById('titolo-film').textContent = proiezioneData.titolo;
    document.getElementById('info-proiezione').textContent = 
        `Sala ${proiezioneData.sala} - ${dataOra} - ${proiezioneData.genere}`;
}

async function caricaPostiOccupati() {
    try {
        const response = await fetch(`http://localhost:5081/api/posti/occupati/${proiezioneId}`);
        if (response.ok) {
            const postiOccupatiResponse = await response.json();
            postiOccupati = postiOccupatiResponse.map(p => ({
                fila: p.fila,
                numero: p.numero
            }));
            console.log('Posti occupati:', postiOccupati);
            
            aggiornaStatoPosti();
        }
    } catch (error) {
        console.error('Errore: ', error);
    }
}

function aggiornaStatoPosti() {
    tuttiPosti.forEach(posto => {
        const occupato = postiOccupati.some(p => 
            p.fila === posto.fila && p.numero === posto.numero
        );
        posto.occupato = occupato;
    });
}

function generaMappaPosti() {
    const mappaPosti = document.getElementById('mappa-posti');
    mappaPosti.innerHTML = '';
    
    const file = ['A', 'B', 'C', 'D', 'E', 'F'];
    
    file.forEach(fila => {
        for (let numero = 1; numero <= 10; numero++) {
            const postoDiv = document.createElement('div');
            postoDiv.className = 'posto';
            postoDiv.dataset.fila = fila;
            postoDiv.dataset.numero = numero;
            postoDiv.textContent = `${fila}${numero}`;
            
            const occupato = postiOccupati.some(p => 
                p.fila === fila && p.numero === numero
            );
            
            if (occupato) {
                postoDiv.classList.add('occupato');
            } else {
                postoDiv.classList.add('libero');
                postoDiv.addEventListener('click', () => selezionaPosto(fila, numero));
            }
            mappaPosti.appendChild(postoDiv);
        }
    });
}

function selezionaPosto(fila, numero) {
    if (postoSelezionato) {
        const postoPrecedente = document.querySelector(`[data-fila="${postoSelezionato.fila}"][data-numero="${postoSelezionato.numero}"]`);
        if (postoPrecedente) {
            postoPrecedente.classList.remove('selezionato');
            postoPrecedente.classList.add('libero');
        }
    }
    
    postoSelezionato = { fila, numero };
    const postoElement = document.querySelector(`[data-fila="${fila}"][data-numero="${numero}"]`);
    postoElement.classList.remove('libero');
    postoElement.classList.add('selezionato');
    
    document.getElementById('posto-selezionato').textContent = `${fila}${numero}`;
    document.getElementById('conferma-acquisto').disabled = false;
}

async function confermaAcquisto() {
    
    try {
        const biglietto = {
            proiezioneRIF: parseInt(proiezioneId),
            postoAssegnato: {
                fila: postoSelezionato.fila,
                numero: postoSelezionato.numero
            },
            costo: 10.00 
        };
        
        const response = await fetch('http://localhost:5081/api/biglietti', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(biglietto)
        });
        
        if (response.ok) {
            const bigliettoCreato = await response.json();
            window.location.href = `../stampaBiglietto/stampaBiglietto.html?id=${bigliettoCreato.id}`;
        }
    } catch (error) {
        console.error('Errore:', error);
    }
}