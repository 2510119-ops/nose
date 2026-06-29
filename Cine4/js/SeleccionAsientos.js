// Seleccion Asientos JavaScript
(function(){
    function actualizarResumen(){
        var pills = document.getElementById('selectedPills');
        var selected = document.querySelectorAll('.asiento-seleccionado');
        pills.innerHTML = '';
        if(selected.length === 0){
            var span = document.createElement('span');
            span.className = 'selected-pill';
            span.textContent = '-';
            pills.appendChild(span);
        } else {
            selected.forEach(function(btn){
                var s = document.createElement('span');
                s.className = 'selected-pill';
                s.textContent = btn.innerText.trim();
                pills.appendChild(s);
            });
        }

        var lblCantidadElement = document.querySelector('[id*="lblCantidad"]');
        if(lblCantidadElement) lblCantidadElement.innerText = selected.length;
    }

    document.addEventListener('click', function(ev){
        var t = ev.target;
        while(t && !t.classList.contains('asiento') && t !== document) t = t.parentElement;
        if(!t || t === document) return;
        if(t.classList.contains('asiento-ocupado')) return;

        if(t.classList.contains('asiento-seleccionado')) t.classList.remove('asiento-seleccionado');
        else t.classList.add('asiento-seleccionado');

        actualizarResumen();
    });

    document.addEventListener('DOMContentLoaded', function(){
        actualizarResumen();
    });
})();
