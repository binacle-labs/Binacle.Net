# frozen_string_literal: true

require 'spec_helper'

RSpec.describe Kramdown::Parser::DocsGfm do
  def ids(markdown)
    html = Jekyll::Converters::Markdown::KramdownParser.new('kramdown' => { 'input' => 'DocsGfm' }).convert(markdown)
    Nokogiri::HTML5.fragment(html).css('h2').map { |heading| heading['id'] }
  end

  it 'makes the same id for an emoji with a variation selector as for one without' do
    expect(ids("## ⚙️ Settings\n\n## 🚀 Setup")).to eq(%w[-settings -setup])
  end

  it 'keeps the number of a keycap' do
    expect(ids('## 1️⃣ Install Docker')).to eq(%w[1-install-docker])
  end

  it 'drops what joins two emoji' do
    expect(ids('## 👨‍💻 Developers')).to eq(%w[-developers])
  end

  it 'numbers two headings that differ only by their emoji' do
    expect(ids("## ⚙️ Settings\n\n## 🚀 Settings")).to eq(%w[-settings -settings-1])
  end

  it 'leaves an id the markdown wrote' do
    expect(ids('## ⚙️ Settings {#mine}')).to eq(%w[mine])
  end
end
