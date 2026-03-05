// Theme switcher (light/dark)
(function(){
  const key = 'theme-preference';
  const stored = localStorage.getItem(key);
  const html = document.documentElement;
  if (stored) html.setAttribute('data-bs-theme', stored);
  const sw = document.getElementById('themeSwitch');
  if (sw){
    sw.checked = (html.getAttribute('data-bs-theme') === 'dark');
    sw.addEventListener('change', () => {
      const next = sw.checked ? 'dark' : 'light';
      html.setAttribute('data-bs-theme', next);
      localStorage.setItem(key, next);
    });
  }
})();
