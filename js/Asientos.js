(function(){
    function actualizarResumen(){
        var pills = document.getElementById('selectedPills');
        if(!pills) return;
        var selected = document.querySelectorAll('.asiento-seleccionado');
        pills.innerHTML = '';
        if(selected.length === 0){
            var span = document.createElement('span');
            span.className = 'selected-pill';
            span.textContent = '0';
            pills.appendChild(span);
        } else {
            selected.forEach(function(btn){
                var s = document.createElement('span');
                s.className = 'selected-pill';
                s.textContent = btn.innerText.trim();
                pills.appendChild(s);
            });
        }

        // Actualizar contador visible (cliente solo) usando data attribute
        var counterId = pills.getAttribute('data-counter');
        if(counterId){
            var lbl = document.getElementById(counterId);
            if(lbl) lbl.innerText = selected.length;
        }
    }

    document.addEventListener('click', function(ev){
        var t = ev.target;
        while(t && !t.classList.contains('asiento') && t !== document) t = t.parentElement;
        if(!t || t === document) return;
        if(t.classList.contains('asiento-ocupado')) return; // no toggle

        if(t.classList.contains('asiento-seleccionado')) t.classList.remove('asiento-seleccionado');
        else t.classList.add('asiento-seleccionado');

        actualizarResumen();
        // allow server postback to occur
    });

    document.addEventListener('DOMContentLoaded', function(){
        actualizarResumen();
    });
})();
