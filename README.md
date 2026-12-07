# Happy Game!

A cheerful registration form with four opportunities to regret signing up. Built with interactive server-side Blazor and Tailwind CSS.

## Play

With the .NET 10 SDK installed, run `dotnet run` in the project folder and open <http://localhost:5265>. The compiled stylesheet is included.

If Windows Application Control blocks the project assembly, open the repository on GitHub, choose **Code → Codespaces → Create codespace on main**, and wait for port **5265** in the **Ports** panel. Open that port in your browser. The container starts the game automatically. If startup fails, inspect `/tmp/happy-game.log` inside the container.

## Edit the styles

Run `npm install` followed by `npm run build:css` after changing Tailwind utility classes. Custom desktop styling lives in `wwwroot/app.css`.
