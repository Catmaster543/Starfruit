# Starfruit
**A lightweight browser based on Chromium made with C# & XAML for Windows** (only).

## Instalation
To run the browser you only need to do the following:
- **Download the [latest](https://github.com/Catmaster543/Starfruit/releases/latest) release .zip file**
- **Extract the .zip file**
- **Open the .exe file inside**, nothing more! :)

## Features
### Base browser features
#### Back/forward
Allows you to go back/forward a page you've visited, just like you'd expect
#### Refresh
Refreshes the page. I know, a real shocker.
All of these main control buttons have a sprite that I made myself; not some generic one.
#### Address bar
The place where you can type the url of the target page you want to reach. You can type the **full addresses** (```https://target.page/smth```), **semi-full address** (```target.page/smth```), just a **normal search** (```How to get free coins in hack club terra??```), **IP addresses** (```192.168.0.23:443```), or even **localhost** (```localhost:80```). 
### Tabs
The **tabs sit in the same row as the window border** does and it was quite a pain to get it there and make it work, but I'm still mentioning it as it really was quite difficult.
**Tab header matches the web you're on** that tab.
**Switch between tabs** by clicking on them. Really new information learned here, huh?
**Make new tabs using the + button** next to the tabs.
**Close tabs using the x** button each one of them has next to it.
### Window style
You might not even know, but base xaml is so, SO ugly.
Thus I re-made the base templates into the **dark style Starfruit is shipped in**.
The window controls (minimize, window mode/close) are also custom, as the moment I moved the tabs to the same row, the default ones disappeared.
## Technicalities
The browser is **based on chromium**, as I've already stated, with its **wrapper** made **as a native windows app**lication **using XAML & C#**. I've measured the browser to use approximately ~200mb of RAM with one tab open, compared to firefox eating up ~900mb (on the exact same page for comparison). Note that the currently listed features have been tested under normal use, but some edge-cases might result in you crashing the browser, so be nice, ok? :)
## AI Usage declaration
The project, as is, includes **no generative AI content**.
Not the readme either; check my lapse if you think otherwise, I have a timelapse of me literary writing these very words.
