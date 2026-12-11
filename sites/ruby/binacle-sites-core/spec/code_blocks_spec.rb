# frozen_string_literal: true

require 'spec_helper'

RSpec.describe Binacle::SitesCore::CodeBlocks, :aggregate_failures do
  def fragment(html)
    Nokogiri::HTML5.fragment(html)
  end

  describe '.name_code_blocks' do
    def rouge(code, attributes = '')
      %(<div class="language-json highlighter-rouge"#{attributes}><div class="highlight"><pre class="highlight">) +
        %(<code class="language-json"><span class="nl">"a"</span>\n#{code}\n</code></pre></div></div>)
    end

    def blocks(html, **, &)
      page = fragment(html)
      described_class.name_code_blocks(page, selector: 'pre', **, &)
      page
    end

    it 'wraps the block' do
      block = blocks(rouge('x')).at_css('div.code-block')

      expect(block.key?('data-code-block')).to be(true)
      expect(block.at_css('pre.code-block__pre')).not_to be_nil
      expect(block.at_css('code').key?('class')).to be(false)
    end

    it 'floats the copy button when the block has no name' do
      block = blocks(rouge('x')).at_css('div.code-block')

      expect(block.at_css('> button')['class']).to eq('copy-button code-block__copy')
      expect(block.at_css('.code-block__head')).to be_nil
    end

    it 'has a head with the name the markdown gives, escaped' do
      block = blocks(rouge('x', ' data-name="a &lt;b&gt;"')).at_css('.code-block')

      expect(block.at_css('.code-block__head > [data-code-lang]').inner_html).to eq('a &lt;b&gt;')
      expect(block.at_css('.code-block__head > button')['class']).to eq('copy-button')
    end

    it 'drops the empty last line and keeps the spans' do
      code = blocks(rouge('x')).at_css('code')

      expect(code.text).to eq(%("a"\nx))
      expect(code.at_css('span.nl')).not_to be_nil
    end

    it 'strips the spans when asked for plain text' do
      code = blocks(rouge('x'), plain: true).at_css('code')

      expect(code.to_html).to eq(%(<code>"a"\nx</code>))
    end

    it 'lets the caller work on the block' do
      page = blocks(rouge('x')) do |pre, code, outer|
        pre['data-seen'] = code['class'] + outer['class'][/language-\w+/]
        nil
      end

      expect(page.at_css('pre')['data-seen']).to eq('language-jsonlanguage-json')
    end

    it 'lets the caller give its own head' do
      page = blocks(rouge('x')) { described_class.code_head(described_class.code_label('mine')) }

      expect(page.at_css('.code-block__head > [data-code-lang]').text).to eq('mine')
    end

    it 'only wraps what the selector finds' do
      page = fragment('<pre class="x"><code>a</code></pre><pre><code>b</code></pre>')
      described_class.name_code_blocks(page, selector: 'pre:not([class])')

      expect(page.css('.code-block').size).to eq(1)
    end

    it 'leaves a pre with no code' do
      expect(blocks('<pre>a</pre>').at_css('.code-block')).to be_nil
    end
  end
end
