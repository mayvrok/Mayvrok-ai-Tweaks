document.addEventListener('DOMContentLoaded', () => {
    // Parallax effect for blobs based on mouse movement
    const blobs = document.querySelectorAll('.blob');
    
    document.addEventListener('mousemove', (e) => {
        const x = e.clientX / window.innerWidth;
        const y = e.clientY / window.innerHeight;
        
        blobs.forEach((blob, index) => {
            const speed = (index + 1) * 20;
            const xOffset = (window.innerWidth / 2 - e.pageX) / speed;
            const yOffset = (window.innerHeight / 2 - e.pageY) / speed;
            
            blob.style.transform = `translate(${xOffset}px, ${yOffset}px)`;
        });
    });

    // Mockup interactive tabs (just visual)
    const navItems = document.querySelectorAll('.nav-item');
    const tweakBtns = document.querySelectorAll('.tweak-btn');
    
    const views = {
        'Gaming': [
            'Enable Game Mode',
            'Disable Xbox Game Bar',
            'Ultimate Performance Plan'
        ],
        'Debloat': [
            'Disable Telemetry',
            'Remove Sponsored Apps',
            'Disable Cortana'
        ],
        'Cleanup': [
            'Clean Temp Files',
            'Flush DNS Cache',
            'Clear Update Cache'
        ]
    };
    
    navItems.forEach(item => {
        item.addEventListener('click', () => {
            // Update active state
            navItems.forEach(nav => nav.classList.remove('active'));
            item.classList.add('active');
            
            // Update buttons text based on view
            const viewName = item.textContent;
            const newBtns = views[viewName];
            
            tweakBtns.forEach((btn, index) => {
                if(newBtns[index]) {
                    btn.textContent = newBtns[index];
                    // Little pop animation
                    btn.style.transform = 'scale(0.95)';
                    setTimeout(() => {
                        btn.style.transform = 'scale(1)';
                    }, 150);
                }
            });
        });
    });
});
